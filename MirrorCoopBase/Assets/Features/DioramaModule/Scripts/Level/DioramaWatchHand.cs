using UnityEngine;

namespace Features.DioramaModule.Level {
    // What the player who looks into a level does there with the mouse. On only while they look.
    public abstract class DioramaWatchHand : MonoBehaviour {
        public abstract void Begin();

        // Nothing while it is off.
        public abstract void End();
    }
}
