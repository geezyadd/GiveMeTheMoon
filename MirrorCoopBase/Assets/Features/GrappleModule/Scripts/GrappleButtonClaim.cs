using UnityEngine;

namespace Features.GrappleModule {
    // Local: something else uses the rope's button for now (an ability being aimed is called off with it), so its presses
    // throw no rope. Held anew every frame; over by itself once nobody does.
    public sealed class GrappleButtonClaim {
        private int _lastFrame = int.MinValue / 2;

        // A press is read at the start of a frame, before anybody could hold the claim in it.
        public bool IsTaken => Time.frameCount - _lastFrame <= 1;

        public void Hold() =>
            _lastFrame = Time.frameCount;
    }
}
