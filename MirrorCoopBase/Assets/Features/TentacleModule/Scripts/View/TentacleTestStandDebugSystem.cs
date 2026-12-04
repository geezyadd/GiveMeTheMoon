#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.View {
    // Debug only, on this peer alone (nothing over the network): a test stand for tuning the tentacle anywhere, the
    // lobby first. It grabs a fixed point in front of the camera at chest height and grows from below and beyond it,
    // as off the ship's side. Bump into it, push it, slap it: each slap takes the configured damage from a local
    // health and is logged; at 0 it lets go. Change the prefab, the ragdoll profile (rebuild with Tools -> Tentacle ->
    // Build Tentacle Assets) or the configuration, then spawn it again. Weapons do not hurt it (the server knows no
    // such tentacle).
    public sealed class TentacleTestStandDebugSystem : IInitializable, IDisposable, ITickable {
        private const string SPAWN_LABEL = "Tentacle test stand: spawn";
        private const string SPAWN_DESCRIPTION = "Spawns a tentacle on this peer only, gripping a point 2.5 m in front of the camera at chest height. Slaps take its local health (logged); at 0 it lets go. Spawning again replaces it.";
        private const string REMOVE_LABEL = "Tentacle test stand: remove";
        private const string REMOVE_DESCRIPTION = "Removes the test stand's tentacle.";
        private const float GRIP_DISTANCE = 2.5f;
        private const float GRIP_BELOW_CAMERA = 0.5f;
        private const int TEST_ID = -1;

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly TentacleConfiguration _configuration;
        private readonly DiContainer _container;
        private IDisposable _spawnRegistration;
        private IDisposable _removeRegistration;
        private GameObject _stand;
        private TentacleBody _body;
        private float _health;

        public TentacleTestStandDebugSystem(IDebugActionRegistry debugActionRegistry, TentacleConfiguration configuration, DiContainer container) {
            _debugActionRegistry = debugActionRegistry;
            _configuration = configuration;
            _container = container;
        }

        public void Initialize() {
            _spawnRegistration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.DIRECTOR, SPAWN_LABEL, SPAWN_DESCRIPTION, ReadSpawnReason, Spawn));
            _removeRegistration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.DIRECTOR, REMOVE_LABEL, REMOVE_DESCRIPTION, ReadRemoveReason, Remove));
        }

        public void Dispose() {
            _spawnRegistration?.Dispose();
            _removeRegistration?.Dispose();
            Remove();
        }

        public void Tick() {
            if (_body == null || !_body.IsGone)
                return;

            Remove();
        }

        private string ReadSpawnReason() =>
            Camera.main == null ? "no camera" : _configuration.AnchorPrefab == null ? "no anchor tentacle prefab in the configuration" : null;

        private string ReadRemoveReason() =>
            _stand == null ? "no test tentacle" : null;

        private void Spawn() {
            Remove();
            Camera camera = Camera.main;
            if (camera == null || _configuration.AnchorPrefab == null)
                return;

            Vector3 forward = camera.transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
            Vector3 grip = camera.transform.position + forward * GRIP_DISTANCE + Vector3.down * GRIP_BELOW_CAMERA;
            // The stand faces away from the camera: its right is the tentacle's "out" side, like a ship's side.
            _stand = new GameObject("TentacleTestStand");
            _stand.transform.SetPositionAndRotation(grip, Quaternion.LookRotation(Vector3.Cross(Vector3.up, forward), Vector3.up));
            Vector3 rootWorld = _stand.transform.TransformPoint(new Vector3(_configuration.RootOutMeters, -_configuration.RootDownMeters, 0f));
            Quaternion rootRotation = TentacleGrabRule.Upright(grip - rootWorld, Quaternion.identity);
            TentacleAnchorGrip anchor = _container.InstantiatePrefabForComponent<TentacleAnchorGrip>(_configuration.AnchorPrefab, rootWorld, rootRotation, _stand.transform);
            _body = anchor.Body;
            _body.Slapped += OnSlapped;
            anchor.Hold(TEST_ID, 0, _stand.transform, Vector3.zero, rootWorld, rootRotation, _configuration.GrabSeconds);
            _health = _configuration.Health;
            Debug.Log($"[Tentacle] Test stand spawned, health {_health}.");
        }

        private void Remove() {
            if (_body != null)
                _body.Slapped -= OnSlapped;

            if (_stand != null)
                UnityEngine.Object.Destroy(_stand);

            _stand = null;
            _body = null;
        }

        private void OnSlapped(TentacleBody body) {
            if (!body.IsHolding)
                return;

            _health -= _configuration.SlapDamage;
            Debug.Log($"[Tentacle] Test stand slapped: health {Mathf.Max(0f, _health)}.");
            if (_health <= 0f)
                body.Release(_configuration.GoneSeconds);
        }
    }
}
#endif
