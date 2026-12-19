using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.ExplosionModule.Darkness {
    // Plays an explosion's darkness on this peer: one instance per prefab, made by the first blast and kept across the
    // scenes; a blast during another starts it over.
    public sealed class ExplosionDarknessPlayer : IDisposable {
        private readonly Dictionary<ExplosionDarkness, ExplosionDarkness> _instances = new();

        public void Play(ExplosionDarkness prefab, Vector3 center, float lightShare) {
            if (_instances.TryGetValue(prefab, out ExplosionDarkness instance) == false || instance == null) {
                instance = Object.Instantiate(prefab);
                instance.name = prefab.name;
                Object.DontDestroyOnLoad(instance.gameObject);
                _instances[prefab] = instance;
            }

            instance.Play(center, lightShare);
        }

        public void Dispose() {
            foreach (ExplosionDarkness instance in _instances.Values)
                if (instance != null)
                    Object.Destroy(instance.gameObject);

            _instances.Clear();
        }
    }
}
