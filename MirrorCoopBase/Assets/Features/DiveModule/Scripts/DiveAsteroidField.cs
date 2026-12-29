using System.Collections.Generic;
using Features.DiveModule.Continuation;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Places;
using Features.DiveModule.Planet;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.DiveModule.ShopArrival;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The dive scene's asteroids: the server lays the field out around this object once, when the scene
    // starts, as far rocks: those near a player become objects from there (DiveFarRocks). Laid out on the first frame both the server side and the
    // injection are there: Mirror starts a scene object before the scene's context has injected it, and Start runs
    // before Mirror has spawned it. None is put into the huge rocks that show up
    // when the planet is gone, nor into the way the shop flies in on. The path of rocks from the players' start to the field is laid out with it, but shows up only when the
    // planet blows up. A run that goes on from a saved one gets the saved field instead (DiveContinuationModel).
    public sealed class DiveAsteroidField : NetworkBehaviour {
        [SerializeField] private DiveAsteroidSpawner _spawner;
        [SerializeField] private DiveFarRocks _farRocks;
        [SerializeField] private DivePlanetRemains _remains;
        [SerializeField] private DiveRockPath _path;
        [SerializeField] private DiveShopArrival _shopArrival;
        [SerializeField] private DiveAirIslands _islands;
        [SerializeField] private DiveProgress _progress;
        [Tooltip("The places of other things in the field.")]
        [SerializeField] private DiveClearSpace[] _clearSpaces;

        private readonly DiveAsteroidLayout _layout = new();
        private readonly DivePlacesLayout _placesLayout = new();
        private IRunLog _runLog;
        private DiveAsteroidFieldConfiguration _configuration;
        private DiveSectorsConfiguration _sectors;
        private DiveContinuationModel _continuation;
        private bool _isLaidOut;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveFieldPlaceModel place, IRunLog runLog,
            DiveContinuationModel continuation, DiveSectorsConfiguration sectors) {
            _sectors = sectors;
            _continuation = continuation;
            _runLog = runLog;
            _configuration = configuration;
            place.Centre = transform.position;
        }

        private void Update() {
            if (_isLaidOut || isServer == false || _configuration == null)
                return;

            _isLaidOut = true;
            if (_continuation.IsContinued) {
                Restore(_continuation.Field);
                return;
            }

            List<DiveAsteroidPlacement> placements = null;
            _remains.RunAtRest(() => {
                placements = _configuration.Places.IsOn
                    ? LayPlacesOut()
                    : _layout.Build(_configuration, transform.position, _spawner.ShapeCount, IsFree);
                _path.LayOut(_configuration, transform.position, _remains.IsClear);
            });
            _farRocks.ServerFill(placements);
        }

        private void Restore(DiveSavedField field) {
            _remains.RunAtRest(() => _path.LayOut(_configuration, transform.position, _remains.IsClear));
            _islands.ServerSpawn(field.Islands);
            _farRocks.ServerRestore(field.Rocks);
            _runLog.Write("field_restored", $"islands={field.Islands.Count} rocks={field.Rocks.Count}");
        }

        private List<DiveAsteroidPlacement> LayPlacesOut() {
            int seed = _configuration.Places.IsNewEveryRun ? Random.Range(0, int.MaxValue) : _configuration.Seed;
            int players = NetworkServer.connections.Count;
            DivePlacesResult result = _placesLayout.Build(_configuration, _sectors, transform.position, _spawner.ShapeCount,
                seed, players, IsFree);
            _progress.ServerSetCrew(players);
            _islands.ServerSpawn(result.Islands);
            _runLog.Write("field_laid_out", $"seed={seed} players={players} places={result.PlaceCount} no_room={result.PlacesWithNoRoom} islands={result.Islands.Count} rocks={result.Rocks.Count} sector_money={string.Join("/", result.SectorMoney)} sector_experience={string.Join("/", result.SectorExperience)}");
            return result.Rocks;
        }

        private bool IsFree(Vector3 point, float radius) =>
            _shopArrival.IsOffWay(point, radius) && IsOffClearSpaces(point, radius) && _remains.IsClear(point, radius);

        private bool IsOffClearSpaces(Vector3 point, float radius) {
            foreach (DiveClearSpace space in _clearSpaces)
                if (space.IsOff(point, radius) == false)
                    return false;

            return true;
        }
    }
}
