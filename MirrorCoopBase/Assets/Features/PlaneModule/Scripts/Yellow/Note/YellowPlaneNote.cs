using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow.Note {
    // The note the yellow plane leaves each time it passes: an envelope that flies off the plane and hangs in space by the platform
    // (this object's place). It flies into the first player who comes near and is gone; from then on the whole crew sees the
    // island's mark (YellowPlaneIslandMark). The server says who takes it, so there is one for the crew.
    public sealed class YellowPlaneNote : NetworkBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("What is seen of it.")]
        [SerializeField] private Transform _look;
        [Tooltip("For the ropes, while it hangs.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The plane has passed once it was this near to the middle of the platform and flies away, metres.")]
        [SerializeField, Min(0f)] private float _passedWithin = 130f;
        [Tooltip("From the plane to its place, seconds.")]
        [SerializeField, Min(0.1f)] private float _flightSeconds = 5f;
        [SerializeField] private float _turnDegreesPerSecond = 40f;
        [Tooltip("The green ring marks it on the screen for a player this near, metres.")]
        [SerializeField, Min(0f)] private float _markedWithin = 60f;
        [Tooltip("It flies to a living player who comes this near, metres.")]
        [SerializeField, Min(0f)] private float _pullDistance = 8f;
        [SerializeField, Min(0.01f)] private float _pullSeconds = 0.4f;

        [SyncVar] private YellowPlaneNoteState _state;

        private DiveWantedItemModel _wantedItem;
        private PlayerControlBlockModel _controlBlock;
        private YellowPlanePassWatch _passWatch;
        private Vector3 _lookScale;

        public bool IsTaken => _state.Phase == YellowPlaneNotePhase.Taken;

        private float SecondsInPhase => (float)(NetworkTime.time - _state.Since);

        [Inject]
        private void InjectDependencies(DiveWantedItemModel wantedItem, PlayerControlBlockModel controlBlock) {
            _wantedItem = wantedItem;
            _controlBlock = controlBlock;
        }

        private void Awake() {
            _passWatch = new YellowPlanePassWatch(_passedWithin);
            _lookScale = _look.localScale;
            _look.gameObject.SetActive(false);
            _collider.enabled = false;
        }

        private void OnDisable() =>
            _wantedItem?.Set(this, null);

        // The plane comes with a new one.
        [Server]
        public void ServerTakeAway() {
            _passWatch.Reset();
            _state = default;
        }

        // The crew knows of the island without it.
        [Server]
        public void ServerMarkTaken() =>
            _state = new YellowPlaneNoteState { Phase = YellowPlaneNotePhase.Taken };

        private void Update() {
            if (isServer)
                ServerStep();

            bool isHanging = _state.Phase == YellowPlaneNotePhase.Dropped;
            _collider.enabled = isHanging && SecondsInPhase >= _flightSeconds;
            _look.gameObject.SetActive(isHanging || (IsTaken && SecondsInPhase < _pullSeconds));
            if (isHanging)
                Hang();
            else if (_look.gameObject.activeSelf)
                FlyToTaker();

            _wantedItem.Set(this, isHanging && IsLocalPlayerNear() ? _look.position : null);
        }

        private void ServerStep() {
            if (_state.Phase == YellowPlaneNotePhase.None)
                WatchPlane();
            else if (_state.Phase == YellowPlaneNotePhase.Dropped && SecondsInPhase >= _flightSeconds)
                GiveToWhoIsNear();
        }

        private void WatchPlane() {
            if (_plane.IsInSight == false) {
                _passWatch.Reset();
                return;
            }

            Vector3 place = _plane.DrawnPosition;
            if (_passWatch.HasJustPassed(Vector3.Distance(place, _plane.transform.position)))
                _state = new YellowPlaneNoteState { Phase = YellowPlaneNotePhase.Dropped, Since = NetworkTime.time, From = place };
        }

        private void GiveToWhoIsNear() {
            CharacterMovableBase taker = YellowPlaneCrew.FindNearest(transform.position, _pullDistance);
            if (taker != null)
                _state = new YellowPlaneNoteState { Phase = YellowPlaneNotePhase.Taken, Since = NetworkTime.time, Taker = taker.netId };
        }

        private void Hang() {
            _look.position = YellowPlaneNoteMotion.PlaceAt(_state.From, transform.position, SecondsInPhase, _flightSeconds);
            _look.localScale = _lookScale;
            _look.Rotate(0f, _turnDegreesPerSecond * Time.deltaTime, 0f, Space.World);
        }

        // Slow at first, then faster and faster into the player.
        private void FlyToTaker() {
            if (NetworkClient.spawned.TryGetValue(_state.Taker, out NetworkIdentity taker) == false
                || taker.TryGetComponent(out CharacterMovableBase movable) == false)
                return;

            float way = Mathf.Clamp01(SecondsInPhase / _pullSeconds);
            way *= way;
            _look.position = Vector3.Lerp(transform.position, movable.DrivenBody.Position + Vector3.up, way);
            _look.localScale = _lookScale * (1f - 0.7f * way);
        }

        // Not while the player is dead or a window has the controls.
        private bool IsLocalPlayerNear() {
            NetworkIdentity player = NetworkClient.localPlayer;
            if (player == null || _controlBlock.IsBlocked || player.TryGetComponent(out CharacterMovableBase movable) == false
                || (player.TryGetComponent(out PlayerLifeBody life) && life.LifeState == PlayerLifeState.Dead))
                return false;

            return Vector3.Distance(movable.DrivenBody.Position, _look.position) <= _markedWithin;
        }
    }
}
