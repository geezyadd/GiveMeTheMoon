using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Planet;
using Features.DiveModule.ShopArrival;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The dive scene's asteroids: the server lays the field out around this object once, when the scene
    // starts, as far rocks: those near a player become objects from there (DiveFarRocks). Laid out on the first frame both the server side and the
    // injection are there: Mirror starts a scene object before the scene's context has injected it, and Start runs
    // before Mirror has spawned it. None is put into the huge rocks that show up
    // when the planet is gone, nor into the way the shop flies in on. The path of rocks from the players' start to the field is laid out with it, but shows up only when the
    // planet blows up.
    public sealed class DiveAsteroidField : NetworkBehaviour {
        [SerializeField] private DiveAsteroidSpawner _spawner;
        [SerializeField] private DiveFarRocks _farRocks;
        [SerializeField] private DivePlanetRemains _remains;
        [SerializeField] private DiveRockPath _path;
        [SerializeField] private DiveShopArrival _shopArrival;

        private readonly DiveAsteroidLayout _layout = new();
        private DiveAsteroidFieldConfiguration _configuration;
        private bool _isLaidOut;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveFieldPlaceModel place) {
            _configuration = configuration;
            place.Centre = transform.position;
        }

        private void Update() {
            if (_isLaidOut || isServer == false || _configuration == null)
                return;

            _isLaidOut = true;
            List<DiveAsteroidPlacement> placements = null;
            _remains.RunAtRest(() => {
                placements = _layout.Build(_configuration, transform.position, _spawner.ShapeCount, IsFree);
                _path.LayOut(_configuration, transform.position, _remains.IsClear);
            });
            _farRocks.ServerFill(placements);
        }

        private bool IsFree(Vector3 point, float radius) =>
            _shopArrival.IsOffWay(point, radius) && _remains.IsClear(point, radius);
    }
}
