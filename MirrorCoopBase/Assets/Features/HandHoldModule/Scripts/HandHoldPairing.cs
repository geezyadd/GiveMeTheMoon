using System.Collections.Generic;
using UnityEngine;

namespace Features.HandHoldModule {
    // The server's grip rule, pure. A pair breaks when either side can no longer hold (released the button, died,
    // sat down), when the partner is gone or paired with someone else, or when the bodies are farther apart than the
    // break distance. Then every player that can hold and is unpaired (broken pairs count as unpaired) grips the
    // nearest other such player within the pair range, in list order.
    public sealed class HandHoldPairing {
        public const uint NO_PARTNER = 0;

        private readonly HashSet<uint> _unpaired = new();

        public void Resolve(IReadOnlyList<HandHoldCandidate> candidates, float pairRange, float breakDistance,
            List<uint> breaks, List<HandHoldPair> pairs) {
            breaks.Clear();
            pairs.Clear();
            _unpaired.Clear();
            CollectBreaks(candidates, breakDistance, breaks);
            for (int i = 0; i < candidates.Count; i++)
                if (candidates[i].IsPaired == false || breaks.Contains(candidates[i].Id))
                    _unpaired.Add(candidates[i].Id);

            CollectPairs(candidates, pairRange, pairs);
        }

        private static void CollectBreaks(IReadOnlyList<HandHoldCandidate> candidates, float breakDistance,
            List<uint> breaks) {
            for (int i = 0; i < candidates.Count; i++) {
                HandHoldCandidate candidate = candidates[i];
                if (candidate.IsPaired && ShouldBreak(candidates, candidate, breakDistance))
                    breaks.Add(candidate.Id);
            }
        }

        private static bool ShouldBreak(IReadOnlyList<HandHoldCandidate> candidates, HandHoldCandidate candidate,
            float breakDistance) {
            if (candidate.CanHold == false || TryFind(candidates, candidate.PartnerId, out HandHoldCandidate partner) == false)
                return true;

            bool isMutual = partner.PartnerId == candidate.Id;
            bool isTooFar = Vector3.Distance(candidate.Position, partner.Position) > breakDistance;
            return partner.CanHold == false || isMutual == false || isTooFar;
        }

        private void CollectPairs(IReadOnlyList<HandHoldCandidate> candidates, float pairRange, List<HandHoldPair> pairs) {
            for (int i = 0; i < candidates.Count; i++) {
                HandHoldCandidate candidate = candidates[i];
                if (IsFree(candidate) == false || TryFindNearestFree(candidates, candidate, pairRange, out uint partnerId) == false)
                    continue;

                _unpaired.Remove(candidate.Id);
                _unpaired.Remove(partnerId);
                pairs.Add(new HandHoldPair(candidate.Id, partnerId));
            }
        }

        private bool TryFindNearestFree(IReadOnlyList<HandHoldCandidate> candidates, HandHoldCandidate candidate,
            float pairRange, out uint partnerId) {
            partnerId = NO_PARTNER;
            float nearest = pairRange;
            for (int i = 0; i < candidates.Count; i++) {
                HandHoldCandidate other = candidates[i];
                if (other.Id == candidate.Id || IsFree(other) == false)
                    continue;

                float distance = Vector3.Distance(candidate.Position, other.Position);
                if (distance > nearest)
                    continue;

                nearest = distance;
                partnerId = other.Id;
            }

            return partnerId != NO_PARTNER;
        }

        private bool IsFree(HandHoldCandidate candidate) =>
            candidate.CanHold && _unpaired.Contains(candidate.Id);

        private static bool TryFind(IReadOnlyList<HandHoldCandidate> candidates, uint id, out HandHoldCandidate found) {
            found = default;
            for (int i = 0; i < candidates.Count; i++) {
                if (candidates[i].Id != id)
                    continue;

                found = candidates[i];
                return true;
            }

            return false;
        }
    }
}
