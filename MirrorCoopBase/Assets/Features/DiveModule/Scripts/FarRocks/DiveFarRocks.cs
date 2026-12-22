using System.Collections.Generic;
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

        // The whole field at once, before anyone has seen it.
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

            foreach (NetworkConnectionToClient connection in _asked)
                _nextSlots[connection] = 0;
        }

        // The rock's object goes, its line stays.
        [Server]
        public void ServerStore(DiveAsteroidHealth rock) {
            Transform place = rock.transform;
            var farRock = new DiveFarRock(place.position, place.rotation, place.localScale.x, rock.Asteroid.SizeClassIndex,
                rock.Asteroid.ServerShapeIndex, rock.VeinVariant);
            NetworkServer.Destroy(rock.gameObject);
            RpcSet(_model.Add(farRock), farRock);
        }

        // The rock is an object again; null when the slot is empty.
        [Server]
        public DiveAsteroidHealth ServerWake(int slot) {
            if (_model.TryGet(slot, out DiveFarRock rock) == false)
                return null;

            Rigidbody body = _spawner.ServerSpawn(new DiveAsteroidPlacement(rock.Position, rock.Size, rock.Rotation,
                rock.ShapeIndex, rock.SizeClassIndex, rock.VeinVariant));
            _model.Remove(slot);
            RpcSet(slot, default);
            _looseBodyDrift.ServerStartDrift(body);
            return body.GetComponent<DiveAsteroidHealth>();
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
