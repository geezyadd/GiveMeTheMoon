using UnityEngine;

namespace Features.DiveModule.Cracking {
    // How the rocks' cracks open on this peer: in jumps, like stone giving way, or smoothly with the damage. A bigger
    // rock, which takes longer to break, has more jumps.
    public sealed class DiveCrackSteps {
        private readonly DiveAsteroidFieldConfiguration _configuration;

        // The debug window turns it over; a rock takes it at its next hit.
        public bool IsOn { get; set; }

        public DiveCrackSteps(DiveAsteroidFieldConfiguration configuration) {
            _configuration = configuration;
            IsOn = configuration.CracksJump;
        }

        // Progress 0 whole to 1 broken, rock size in metres. The cracks all over a rock and around each hit take the same jumps, so
        // while it is drilled in one place they jump together.
        public float OfRock(float progress, float rockSize) =>
            Shown(progress, _configuration.RockCrackJumps, rockSize, 0);

        public float OfVein(float progress, float rockSize, int index) =>
            Shown(progress, _configuration.VeinCrackJumps, rockSize, 1 + index);

        private float Shown(float progress, int jumps, float rockSize, int place) {
            if (IsOn == false)
                return progress;

            float share = DiveRockGlowSize.Share(rockSize, _configuration.GlowReferenceSize, _configuration.GlowSizeFalloff);
            // The size is the same on every peer and its own on every rock.
            int seed = Mathf.RoundToInt(rockSize * 1000f) * 131 + place;
            return DiveCrackStepRule.Shown(progress, Mathf.RoundToInt(jumps / share), _configuration.CrackJumpUnevenness,
                _configuration.CrackJumpRush, seed);
        }
    }
}
