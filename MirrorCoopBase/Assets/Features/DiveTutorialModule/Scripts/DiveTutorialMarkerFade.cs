using UnityEngine;

namespace Features.DiveTutorialModule {
    // Which target the marker is drawn on and how solid it is: at once on a new target, and fading on the old one once it is
    // gone. A target of another source waits until the old one has faded.
    public sealed class DiveTutorialMarkerFade {
        public DiveTutorialMarkerTarget Shown { get; private set; }
        // 0 hidden, 1 solid.
        public float Visibility { get; private set; }

        public void Step(DiveTutorialMarkerTarget? target, float fadeSeconds, float deltaTime) {
            if (target.HasValue == false || (Visibility > 0f && target.Value.Source != Shown.Source))
                Visibility = fadeSeconds > 0f ? Mathf.Max(0f, Visibility - deltaTime / fadeSeconds) : 0f;

            if (target.HasValue == false || (Visibility > 0f && target.Value.Source != Shown.Source))
                return;

            Shown = target.Value;
            Visibility = 1f;
        }
    }
}
