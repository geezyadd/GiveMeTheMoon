using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.ShipModule.Scripts.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShipModule.Scripts.Overboard {
    // Server, a few times a second: loose items drift in open space like players. An item nobody holds, simulated by
    // the server's physics (not deck cargo, not installed, not held), or a loose body marked OverboardDriftBody, that is outside the ship's volume and every
    // overboard area loses its gravity and its speed fades to a slow drift; in flight it stays where it was and falls
    // behind the ship. Right over a floor again it gets gravity back; too far from all of them it is removed.
    // Clients see it through the item's network body, so nothing here is synced.
    // A check of one body asks every floor of every area, and the dive has hundreds of rocks: a rock (a marked body)
    // drifting far from all areas is left alone until a zone sees it come near (OverboardBodyZone), and is checked only
    // in its turn. Items are always checked: one may be carried out in a hand and let go there. So is every body while
    // there is a ship or an area without a zone.
    public sealed class ShipOverboardItemSystem : ITickable, ILooseBodyDrift {
        private const float CHECK_INTERVAL_SECONDS = 0.2f;

        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IShipOverboardRule _shipOverboardRule;
        private readonly OverboardAreas _overboardAreas;
        private readonly ShipOverboardConfiguration _shipOverboardConfiguration;
        private readonly Dictionary<Rigidbody, DriftingItem> _drifting = new();
        private readonly FarDriftBodies _farBodies = new();
        private readonly HashSet<Rigidbody> _nearBodies = new();
        private readonly List<Rigidbody> _gone = new();
        private readonly List<GameObject> _removed = new();
        private float _nextCheckTime;

        public ShipOverboardItemSystem(
            IShipRunBindingModel shipRunBindingModel,
            IShipOverboardRule shipOverboardRule,
            OverboardAreas overboardAreas,
            ShipOverboardConfiguration shipOverboardConfiguration) {
            _shipRunBindingModel = shipRunBindingModel;
            _shipOverboardRule = shipOverboardRule;
            _overboardAreas = overboardAreas;
            _shipOverboardConfiguration = shipOverboardConfiguration;
        }

        public void Tick() {
            if (NetworkServer.active == false) {
                _drifting.Clear();
                _farBodies.Clear();
                return;
            }

            if (Time.time < _nextCheckTime)
                return;

            _nextCheckTime = Time.time + CHECK_INTERVAL_SECONDS;
            ForgetGoneItems();
            ShipBase ship = _shipRunBindingModel.Ship;
            CheckAll(ship, AreFarBodiesLeftAlone(ship));

            for (int i = 0; i < _removed.Count; i++)
                if (_removed[i] != null)
                    NetworkServer.Destroy(_removed[i]);
            _removed.Clear();
        }

        public void ServerStartDrift(Rigidbody body) {
            if (NetworkServer.active && _drifting.ContainsKey(body) == false)
                BeginDrift(body);
        }

        private bool AreFarBodiesLeftAlone(ShipBase ship) {
            _nearBodies.Clear();
            if (ship == null && _overboardAreas.TryCollectNearBodies(_nearBodies))
                return true;

            _farBodies.Clear();
            return false;
        }

        private void CheckAll(ShipBase ship, bool leavesFarBodiesAlone) {
            int turns = Mathf.CeilToInt(_shipOverboardConfiguration.FarBodyCheckSeconds / CHECK_INTERVAL_SECONDS);
            _farBodies.NextTurn(turns);
            foreach (NetworkIdentity identity in NetworkServer.spawned.Values) {
                if (identity == null || _farBodies.CanSkip(identity.netId, _nearBodies, turns))
                    continue;

                bool isItem = identity.TryGetComponent(out Grabbable grabbable);
                if ((isItem == false && identity.TryGetComponent(out OverboardDriftBody _) == false)
                    || identity.TryGetComponent(out Rigidbody body) == false)
                    continue;

                Check(ship, grabbable, body);
                if (leavesFarBodiesAlone && isItem == false)
                    _farBodies.Set(identity.netId, body, _drifting.ContainsKey(body) && _nearBodies.Contains(body) == false);
            }
        }

        // The grabbable is null for a marked loose body.
        private void Check(ShipBase ship, Grabbable grabbable, Rigidbody body) {
            bool isDrifting = _drifting.TryGetValue(body, out DriftingItem drifting);
            // Held, pinned on the flying deck or installed: whatever moves it now, it is not drifting any more.
            if ((grabbable != null && grabbable.CanBeGrabbed == false) || body.isKinematic) {
                if (isDrifting)
                    EndDrift(body, drifting);
                return;
            }

            // Only what the rule asks about: whether a drifting one is over a floor and how far it is (one in an area's
            // zone is near), whether any other is still in a safe space. Each asks every floor of every area.
            Vector3 position = body.worldCenterOfMass;
            bool isFar = isDrifting && _nearBodies.Contains(body) == false;
            ShipOverboardItemState state = new ShipOverboardItemState(isDrifting,
                isDrifting == false && IsInSafeSpace(ship, position),
                isDrifting && IsOverFloor(ship, position),
                isDrifting ? Time.time - drifting.StartTime : 0f,
                isFar ? DistanceToSafeSpace(ship, position) : 0f);
            switch (_shipOverboardRule.DecideItem(state)) {
                case ShipOverboardItemDecision.BeginDrift:
                    BeginDrift(body);
                    break;
                case ShipOverboardItemDecision.EndDrift:
                    EndDrift(body, drifting);
                    break;
                case ShipOverboardItemDecision.Remove:
                    _drifting.Remove(body);
                    _removed.Add(body.gameObject);
                    break;
            }
        }

        private bool IsInSafeSpace(ShipBase ship, Vector3 position) =>
            (ship != null && _shipOverboardRule.IsInShipVolume(ship.DeckGeometry, ship.ToShipLocal(position)))
            || _overboardAreas.Contains(position);

        private bool IsOverFloor(ShipBase ship, Vector3 position) =>
            (ship != null && _shipOverboardRule.IsOverShipDeck(ship.DeckGeometry, ship.ToShipLocal(position)))
            || _overboardAreas.IsOverFloor(position);

        private float DistanceToSafeSpace(ShipBase ship, Vector3 position) {
            float distance = _overboardAreas.TryFindNearest(position, false, out _, out float areaDistance) ? areaDistance : float.PositiveInfinity;
            if (ship != null)
                distance = Mathf.Min(distance, Vector3.Distance(position, ship.transform.position));
            return float.IsPositiveInfinity(distance) ? 0f : distance;
        }

        private void BeginDrift(Rigidbody body) {
            _drifting[body] = new DriftingItem(Time.time, body.useGravity, body.linearDamping, body.angularDamping);
            body.useGravity = false;
            bool hasOwnDamping = body.TryGetComponent(out OverboardDriftBody driftBody) && driftBody.HasOwnDriftDamping;
            body.linearDamping = hasOwnDamping
                ? driftBody.DriftLinearDamping
                : _shipOverboardConfiguration.ItemDriftLinearDamping;
            body.angularDamping = hasOwnDamping
                ? driftBody.DriftAngularDamping
                : _shipOverboardConfiguration.ItemDriftAngularDamping;
            body.WakeUp();
        }

        private void EndDrift(Rigidbody body, DriftingItem drifting) {
            _drifting.Remove(body);
            body.useGravity = drifting.UsedGravity;
            body.linearDamping = drifting.LinearDamping;
            body.angularDamping = drifting.AngularDamping;
            body.WakeUp();
        }

        private void ForgetGoneItems() {
            foreach (Rigidbody body in _drifting.Keys)
                if (OverboardDriftBody.IsGone(body))
                    _gone.Add(body);

            for (int i = 0; i < _gone.Count; i++)
                _drifting.Remove(_gone[i]);
            _gone.Clear();
        }

        private readonly struct DriftingItem {
            public DriftingItem(float startTime, bool usedGravity, float linearDamping, float angularDamping) {
                StartTime = startTime;
                UsedGravity = usedGravity;
                LinearDamping = linearDamping;
                AngularDamping = angularDamping;
            }

            public float StartTime { get; }
            public bool UsedGravity { get; }
            public float LinearDamping { get; }
            public float AngularDamping { get; }
        }
    }
}
