using UnityEngine;

namespace Features.FlightFieldModule.Scripts.Rocks {
    public interface IFieldRockBreakEffectPool {
        // Plays a free (or new) break effect under the parent at a world position; without dust only the chunks fly.
        public void Play(Transform parent, Vector3 position, float diameter, Material rockMaterial, bool withDust = true);
    }
}
