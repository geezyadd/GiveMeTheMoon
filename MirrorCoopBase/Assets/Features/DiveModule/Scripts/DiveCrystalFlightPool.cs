using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.DiveModule {
    // The objects of the flying crystals: one whose flight is over is the next one's. A big rock throws out hundreds of them
    // within a second.
    public sealed class DiveCrystalFlightPool {
        private readonly Dictionary<DiveCrystalFlight, Stack<DiveCrystalFlight>> _free = new();
        private readonly DiveCrystalDrawer _drawer;
        private readonly DiveAsteroidFieldConfiguration _configuration;

        public DiveCrystalFlightPool(DiveCrystalDrawer drawer, DiveAsteroidFieldConfiguration configuration) {
            _drawer = drawer;
            _configuration = configuration;
        }

        // Made ahead, so many of every prefab.
        public void Prepare(DiveCrystalFlight prefab, int count, Scene scene) {
            Stack<DiveCrystalFlight> free = FreeOf(prefab);
            while (free.Count < count)
                free.Push(Make(prefab, scene));
        }

        // Ready to Fly; it comes back by itself.
        public DiveCrystalFlight Take(DiveCrystalFlight prefab, Scene scene) {
            Stack<DiveCrystalFlight> free = FreeOf(prefab);
            // Those of a scene that is gone are destroyed.
            while (free.TryPop(out DiveCrystalFlight crystal))
                if (crystal != null)
                    return crystal;

            return Make(prefab, scene);
        }

        // The scene the crystals belong to goes, and they with it.
        public void Clear() =>
            _free.Clear();

        private DiveCrystalFlight Make(DiveCrystalFlight prefab, Scene scene) {
            DiveCrystalFlight crystal = Object.Instantiate(prefab);
            SceneManager.MoveGameObjectToScene(crystal.gameObject, scene);
            crystal.Attach(_drawer, _drawer.LookOf(prefab), _configuration, over => FreeOf(prefab).Push(over));
            return crystal;
        }

        private Stack<DiveCrystalFlight> FreeOf(DiveCrystalFlight prefab) {
            if (_free.TryGetValue(prefab, out Stack<DiveCrystalFlight> free) == false)
                _free.Add(prefab, free = new Stack<DiveCrystalFlight>());

            return free;
        }
    }
}
