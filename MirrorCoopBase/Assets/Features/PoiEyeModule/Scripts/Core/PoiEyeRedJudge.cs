using System.Collections.Generic;
using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // One red signal's circles: a moment after red begins, every live player on the bridge or the finish who held the
    // mark when red began and is not knocked down gets a circle on the floor under them (a jumper right under them); a
    // mark gained during red, later arrivals and the start pad get none. Whether a player left their circle is judged
    // by that player's own peer (PoiEyeOwnCircle) and reported; a report catches them once per red, as long as they
    // still hold a circle: whoever the eye's own blast reached has none until the red ends.
    public sealed class PoiEyeRedJudge {
        private readonly List<PoiEyeCircle> _circles = new();
        private readonly HashSet<string> _released = new();
        private readonly HashSet<string> _markedAtStart = new();

        private double _placesAt = double.PositiveInfinity;
        private bool _isPlaced;

        public IReadOnlyList<PoiEyeCircle> Circles =>
            _circles;

        public void BeginRed(double placesAt, IReadOnlyList<PoiEyeWalker> walkers) {
            EndRed();
            _placesAt = placesAt;
            for (int i = 0; i < walkers.Count; i++) {
                if (walkers[i].HasMark)
                    _markedAtStart.Add(walkers[i].Id);
            }
        }

        public void EndRed() {
            _circles.Clear();
            _released.Clear();
            _markedAtStart.Clear();
            _placesAt = double.PositiveInfinity;
            _isPlaced = false;
        }

        // True when the circles were put down on this step.
        public bool TryPlaceCircles(double now, IReadOnlyList<PoiEyeWalker> walkers) {
            if (_isPlaced || now < _placesAt)
                return false;

            _isPlaced = true;
            for (int i = 0; i < walkers.Count; i++) {
                if (GetsCircle(walkers[i]))
                    _circles.Add(new PoiEyeCircle(walkers[i].Id, walkers[i].Floor));
            }

            return true;
        }

        // Takes away the circles of players who died or are gone; true when any went.
        public bool Prune(IReadOnlyList<PoiEyeWalker> walkers) {
            int before = _circles.Count;
            for (int i = _circles.Count - 1; i >= 0; i--) {
                if (TryFind(walkers, _circles[i].PlayerId, out PoiEyeWalker walker) == false || walker.IsAlive == false)
                    _circles.RemoveAt(i);
            }

            return _circles.Count != before;
        }

        // The player reported leaving their circle: true (and the circle goes) when they still held one.
        public bool Catch(string playerId) {
            for (int i = 0; i < _circles.Count; i++) {
                if (_circles[i].PlayerId != playerId)
                    continue;

                _circles.RemoveAt(i);
                return true;
            }

            return false;
        }

        // The eye's blast reached the player: no more checks in this red. True when their circle went.
        public bool Release(string playerId) {
            _released.Add(playerId);
            for (int i = 0; i < _circles.Count; i++) {
                if (_circles[i].PlayerId != playerId)
                    continue;

                _circles.RemoveAt(i);
                return true;
            }

            return false;
        }

        private bool GetsCircle(PoiEyeWalker walker) =>
            walker.IsAlive && walker.HasMark && _markedAtStart.Contains(walker.Id) && walker.IsOnBridge && walker.IsKnockedDown == false && _released.Contains(walker.Id) == false;

        private static bool TryFind(IReadOnlyList<PoiEyeWalker> walkers, string id, out PoiEyeWalker walker) {
            walker = default;
            for (int i = 0; i < walkers.Count; i++) {
                if (walkers[i].Id != id)
                    continue;

                walker = walkers[i];
                return true;
            }

            return false;
        }
    }
}
