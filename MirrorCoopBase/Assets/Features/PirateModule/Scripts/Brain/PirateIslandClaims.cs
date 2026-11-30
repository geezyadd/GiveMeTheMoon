using System.Collections.Generic;

namespace Features.PirateModule.Brain {
    // Server: which island each pirate stands on and which one it flies to, so the patrol sends them to different
    // islands. Islands are indices in a patrol's own list, so only pirates of the same patrol count. A pirate's entry goes when its brain stops (death, the lobby going away).
    public sealed class PirateIslandClaims {
        private readonly Dictionary<PirateBrainBody, Claim> _claims = new();

        public void SetCurrent(PirateBrainBody body, int island) {
            _claims.TryGetValue(body, out Claim claim);
            _claims[body] = new Claim(island, claim.Target);
        }

        public void SetTarget(PirateBrainBody body, int island) {
            _claims.TryGetValue(body, out Claim claim);
            _claims[body] = new Claim(claim.Current, island);
        }

        public void Release(PirateBrainBody body) =>
            _claims.Remove(body);

        // For each island: whether a pirate other than this one stands on it or flies to it.
        public void FillTakenByOthers(PirateBrainBody body, int islandCount, List<bool> taken) {
            taken.Clear();
            for (int i = 0; i < islandCount; i++)
                taken.Add(false);

            foreach (KeyValuePair<PirateBrainBody, Claim> pair in _claims) {
                if (pair.Key == body || ReferenceEquals(pair.Key.Islands, body.Islands) == false)
                    continue;

                Mark(pair.Value.Current, taken);
                Mark(pair.Value.Target, taken);
            }
        }

        private static void Mark(int island, List<bool> taken) {
            if (island >= 0 && island < taken.Count)
                taken[island] = true;
        }

        private readonly struct Claim {
            public readonly int Current;
            public readonly int Target;

            public Claim(int current, int target) {
                Current = current;
                Target = target;
            }
        }
    }
}
