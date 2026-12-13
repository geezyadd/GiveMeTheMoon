using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // A loose rock floating around the platform, as heavy as its size. The size is the object's scale, which the spawn
    // carries to every peer, so every peer works out the same mass (a rope's pull uses it on the puller's peer too).
    // Its OverboardDriftBody makes it fall on a platform and drift weightless off it, like an item. The server
    // simulates it; clients see it by its network body.
    public sealed class DiveAsteroid : NetworkBehaviour {
        [SerializeField] private Rigidbody _body;

        private DiveAsteroidFieldConfiguration _configuration;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        public override void OnStartServer() =>
            ApplyBody();

        public override void OnStartClient() =>
            ApplyBody();

        private void ApplyBody() {
            float size = transform.localScale.x;
            _body.mass = Mathf.Max(_configuration.Density * size * size * size, 1f);
        }
    }
}
