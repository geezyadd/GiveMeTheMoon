using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Pooling {
    // Server: spreads the breaking of many rocks at once over some frames. A break makes the pieces, pays for the crystals and
    // plays the effects; a rocket, a black hole or the armoured plane breaks up to a dozen rocks in one frame. A rock with no
    // health that waits for its turn is dead already, it only still stands there for a few hundredths of a second.
    public sealed class DiveRockBreakQueue : ITickable {
        private readonly Queue<DiveRockTicket> _waiting = new();
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private int _frame = -1;
        private int _brokenInFrame;

        public DiveRockBreakQueue(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        public void ServerBreak(DiveAsteroidHealth rock) {
            if (_waiting.Count == 0 && TryTakeTurn())
                rock.ServerFallApart();
            else
                _waiting.Enqueue(new DiveRockTicket(rock));
        }

        public void Tick() {
            if (NetworkServer.active == false) {
                _waiting.Clear();
                return;
            }

            while (_waiting.TryPeek(out DiveRockTicket next)) {
                if (next.IsThere && TryTakeTurn() == false)
                    return;

                _waiting.Dequeue();
                if (next.IsThere)
                    next.Rock.ServerFallApart();
            }
        }

        private bool TryTakeTurn() {
            if (_frame != Time.frameCount) {
                _frame = Time.frameCount;
                _brokenInFrame = 0;
            }

            if (_brokenInFrame >= _configuration.MostBreaksPerFrame)
                return false;

            _brokenInFrame++;
            return true;
        }
    }
}
