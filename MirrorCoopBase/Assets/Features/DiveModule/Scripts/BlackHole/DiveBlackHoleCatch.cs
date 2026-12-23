using System.Collections.Generic;
using Features.ExplosionModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Server: the rocks one open black hole holds. They pass through each other while they swirl, and the hole's own
    // pulling waves do not throw them (it is their explosion receiver and ignores the hit).
    internal sealed class DiveBlackHoleCatch : IExplosionReceiver {
        // Rocks that overlap when the hole lets go part softly, m/s.
        private const float PART_SPEED = 1.5f;

        private readonly List<DiveHeldRock> _held = new();
        private readonly List<Rigidbody> _bodies = new();
        private readonly IExplosionReceiverRegistry _receivers;
        private readonly DiveBlackHoleSwirl _swirl;
        private readonly float _reach;
        private readonly float _maxInnerRadius;
        private readonly float _openSeconds;
        private float _seconds;
        private bool _isClosed;

        public DiveBlackHoleCatch(Vector3 center, float reach, float maxInnerRadius, float openSeconds,
            DiveBlackHoleSwirl swirl, IExplosionReceiverRegistry receivers) {
            Center = center;
            _reach = reach;
            _maxInnerRadius = maxInnerRadius;
            _openSeconds = openSeconds;
            _swirl = swirl;
            _receivers = receivers;
        }

        public Vector3 Center { get; }
        public IReadOnlyList<Rigidbody> Parts => _bodies;
        public bool IsOver => _seconds >= _openSeconds + _swirl.CalmSeconds;

        public void ReceiveExplosion(ExplosionHit hit) {
        }

        public void Step(IReadOnlyList<DiveAsteroidHealth> rocks, HashSet<Rigidbody> taken, float deltaTime) {
            _seconds += deltaTime;
            DropGone(taken);
            if (_seconds < _openSeconds) {
                CatchNew(rocks, taken);
                for (int i = 0; i < _held.Count; i++)
                    _held[i].Lead(Center, _reach, _maxInnerRadius, deltaTime);

                return;
            }

            if (_isClosed == false)
                Close();
            for (int i = 0; i < _held.Count; i++)
                _held[i].Calm(_seconds - _openSeconds);
        }

        public void LetGo(HashSet<Rigidbody> taken) {
            if (_isClosed == false)
                Close();
            for (int i = 0; i < _held.Count; i++) {
                _held[i].LetGo();
                taken.Remove(_held[i].Body);
            }

            _held.Clear();
        }

        // Every breakable rock the pull touches, the pieces of a broken one too.
        public void CatchNew(IReadOnlyList<DiveAsteroidHealth> rocks, HashSet<Rigidbody> taken) {
            int before = _held.Count;
            for (int i = 0; i < rocks.Count; i++) {
                DiveAsteroidHealth rock = rocks[i];
                if (rock == null || rock.IsAlive == false || rock.IsUnbreakable || IsTouched(rock.transform) == false
                    || rock.TryGetComponent(out Rigidbody body) == false || body.isKinematic || taken.Add(body) == false)
                    continue;

                DiveHeldRock held = new(rock, body, _swirl, Center, Vector3.up);
                rock.Rest.ServerKeepAwake(_openSeconds + _swirl.CalmSeconds + 1f - _seconds);
                for (int other = 0; other < _held.Count; other++)
                    SetPassing(held, _held[other], true);
                _held.Add(held);
                _bodies.Add(body);
            }

            if (_held.Count != before)
                TellReceivers();
        }

        private bool IsTouched(Transform rock) {
            float reach = _reach + rock.localScale.x * 0.5f;
            return (rock.position - Center).sqrMagnitude <= reach * reach;
        }

        private void DropGone(HashSet<Rigidbody> taken) {
            for (int i = _held.Count - 1; i >= 0; i--) {
                if (_held[i].IsThere)
                    continue;

                _held[i].LetGo();
                taken.Remove(_held[i].Body);
                _bodies.Remove(_held[i].Body);
                _held.RemoveAt(i);
            }
        }

        private void Close() {
            _isClosed = true;
            _receivers.Remove(this);
            for (int i = 0; i < _held.Count; i++) {
                if (_held[i].IsThere == false)
                    continue;

                _held[i].Body.maxDepenetrationVelocity = PART_SPEED;
                for (int other = 0; other < i; other++)
                    SetPassing(_held[i], _held[other], false);
            }
        }

        // The registry reads the parts when a receiver is added.
        private void TellReceivers() {
            _receivers.Remove(this);
            _receivers.Add(this);
        }

        private static void SetPassing(DiveHeldRock one, DiveHeldRock other, bool isPassing) {
            for (int i = 0; i < one.Colliders.Count; i++)
                for (int j = 0; j < other.Colliders.Count; j++)
                    if (one.Colliders[i] != null && other.Colliders[j] != null)
                        Physics.IgnoreCollision(one.Colliders[i], other.Colliders[j], isPassing);
        }
    }
}
