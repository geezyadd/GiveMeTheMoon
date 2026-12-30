using System.Collections.Generic;
using Features.DiveModule.Continuation;
using Features.DiveModule.Veins;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule.FarRocks {
    // Turns rocks into data and back on the server and tells every peer. A far rock is one line in DiveFarRockModel: no
    // object, no body, no network identity. A peer that comes asks for the whole list and gets it in parts over some
    // frames; every change goes to everyone at once. Both name the slot, so their order does not matter.
    public sealed class DiveFarRocks : NetworkBehaviour {
        private const float AIMED_AWAKE_SECONDS = 10f;

        [SerializeField] private DiveAsteroidSpawner _spawner;

        private readonly HashSet<NetworkConnectionToClient> _asked = new();
        private readonly Dictionary<NetworkConnectionToClient, int> _nextSlots = new();
        private readonly List<NetworkConnectionToClient> _sending = new();
        private DiveFarRockModel _model;
        private DiveFarRockWaker _waker;
        private DiveAsteroidFieldConfiguration _configuration;
        private ILooseBodyDrift _looseBodyDrift;
        private bool _isAskSent;

        [Inject]
        private void InjectDependencies(DiveFarRockModel model, DiveFarRockWaker waker,
            DiveAsteroidFieldConfiguration configuration, ILooseBodyDrift looseBodyDrift) {
            _model = model;
            _waker = waker;
            _configuration = configuration;
            _looseBodyDrift = looseBodyDrift;
            _model.Clear();
            _waker.Attach(this);
        }

        private void OnDestroy() {
            if (_waker != null && _waker.Detach(this))
                _model.Clear();
        }

        private void Update() {
            if (_model == null)
                return;

            if (isServer)
                ServerSendParts();
            else if (isClient && NetworkClient.ready && _isAskSent == false) {
                _isAskSent = true;
                CmdAskAll();
            }
        }

        // Many rocks at once: the whole field before anyone has seen it, or more of them later.
        [Server]
        public void ServerFill(IReadOnlyList<DiveAsteroidPlacement> placements) {
            for (int i = 0; i < placements.Count; i++) {
                DiveAsteroidPlacement placement = placements[i];
                int shapeCount = _spawner.ShapesOf(placement.SizeClassIndex).Length;
                if (shapeCount > 0)
                    _model.Add(new DiveFarRock(placement.Position, placement.Rotation, placement.Size,
                        placement.SizeClassIndex, placement.ShapeIndex % shapeCount,
                        Random.Range(0, DiveRockVeins.VARIANT_COUNT)));
            }

            ServerSendAllAnew();
        }

        // The field of a saved run: whole rocks as data, a damaged one as an object, for its health is only there.
        [Server]
        public void ServerRestore(IReadOnlyList<DiveSavedRock> rocks) {
            foreach (DiveSavedRock saved in rocks) {
                DiveFarRock rock = saved.Rock;
                if (_spawner.ShapesOf(rock.SizeClassIndex).Length == 0)
                    continue;

                if (saved.IsWhole)
                    _model.Add(new DiveFarRock(rock.Position, rock.Rotation, rock.Size, rock.SizeClassIndex,
                        rock.ShapeIndex % _spawner.ShapesOf(rock.SizeClassIndex).Length, rock.VeinVariant));
                else
                    ServerSpawn(rock).ServerRestoreHealth(saved.Health);
            }

            ServerSendAllAnew();
        }

        public static DiveFarRock DataOf(DiveAsteroidHealth rock) {
            Transform place = rock.transform;
            return new DiveFarRock(place.position, place.rotation, place.localScale.x, rock.Asteroid.SizeClassIndex,
                rock.Asteroid.ServerShapeIndex, rock.VeinVariant);
        }

        // The rock's object goes, its line stays.
        [Server]
        public void ServerStore(DiveAsteroidHealth rock) {
            DiveFarRock farRock = DataOf(rock);
            _spawner.ServerRemove(rock);
            RpcSet(_model.Add(farRock), farRock);
        }

        // The rock is an object again; null when the slot is empty.
        [Server]
        public DiveAsteroidHealth ServerWake(int slot) {
            if (_model.TryGet(slot, out DiveFarRock rock) == false)
                return null;

            DiveAsteroidHealth woken = ServerSpawn(rock);
            _model.Remove(slot);
            RpcSet(slot, default);
            return woken;
        }

        // The rock is gone for good.
        [Server]
        public void ServerRemove(int slot) {
            _model.Remove(slot);
            RpcSet(slot, default);
        }

        // Many at once.
        [Server]
        public void ServerRemove(IReadOnlyList<int> slots) {
            foreach (int slot in slots)
                _model.Remove(slot);

            ServerSendAllAnew();
        }

        private DiveAsteroidHealth ServerSpawn(in DiveFarRock rock) {
            Rigidbody body = _spawner.ServerSpawn(new DiveAsteroidPlacement(rock.Position, rock.Size, rock.Rotation,
                rock.ShapeIndex, rock.SizeClassIndex, rock.VeinVariant));
            _looseBodyDrift.ServerStartDrift(body);
            return body.GetComponent<DiveAsteroidHealth>();
        }

        private void ServerSendAllAnew() {
            foreach (NetworkConnectionToClient connection in _asked)
                _nextSlots[connection] = 0;
        }

        // This peer's player aims at far rocks: the server makes objects of them, so a long rope can take one.
        public void AskToWake(int[] slots) {
            if (isClient)
                CmdWake(slots);
        }

        [Command(requiresAuthority = false)]
        private void CmdWake(int[] slots) {
            for (int i = 0; i < Mathf.Min(slots.Length, _configuration.AimWakeCount); i++) {
                DiveAsteroidHealth rock = ServerWake(slots[i]);
                if (rock != null)
                    rock.Rest.ServerKeepAwake(AIMED_AWAKE_SECONDS);
            }
        }

        [Command(requiresAuthority = false)]
        private void CmdAskAll(NetworkConnectionToClient sender = null) {
            _asked.Add(sender);
            _nextSlots[sender] = 0;
        }

        private void ServerSendParts() {
            if (_nextSlots.Count == 0)
                return;

            _sending.Clear();
            _sending.AddRange(_nextSlots.Keys);
            foreach (NetworkConnectionToClient connection in _sending)
                ServerSendPart(connection, _nextSlots[connection]);
        }

        private void ServerSendPart(NetworkConnectionToClient connection, int first) {
            bool isGone = NetworkServer.connections.TryGetValue(connection.connectionId, out NetworkConnectionToClient current)
                == false || current != connection;
            int count = Mathf.Min(_configuration.FarRocksSentPerFrame, _model.SlotCount - first);
            if (isGone || count <= 0) {
                _nextSlots.Remove(connection);
                if (isGone)
                    _asked.Remove(connection);
                return;
            }

            var part = new DiveFarRock[count];
            for (int i = 0; i < count; i++)
                _model.TryGet(first + i, out part[i]);
            TargetSetPart(connection, first, part);
            _nextSlots[connection] = first + count;
        }

        [TargetRpc]
        private void TargetSetPart(NetworkConnectionToClient target, int first, DiveFarRock[] rocks) {
            for (int i = 0; i < rocks.Length; i++)
                _model.Set(first + i, rocks[i]);
        }

        [ClientRpc]
        private void RpcSet(int slot, DiveFarRock rock) {
            if (isServer == false)
                _model.Set(slot, rock);
        }
    }
}
