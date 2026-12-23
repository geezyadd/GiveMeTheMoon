using System.Collections.Generic;
using Features.DiveModule.Leading;
using Features.ExplosionModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Server: the rocks one open black hole holds. They pass through each other while they swirl, and the hole's own
    // pulling waves do not throw them (DiveRockGroup).
    internal sealed class DiveBlackHoleCatch {
        private readonly List<DiveHeldRock> _held = new();
        private readonly DiveRockGroup _group;
        private readonly Vector3 _center;
        private readonly DiveBlackHoleSwirl _swirl;
        private readonly float _reach;
        private readonly float _maxInnerRadius;
        private readonly float _openSeconds;
        private float _seconds;
        private bool _isClosed;

        public DiveBlackHoleCatch(Vector3 center, float reach, float maxInnerRadius, float openSeconds,
            DiveBlackHoleSwirl swirl, IExplosionReceiverRegistry receivers) {
            _center = center;
            _reach = reach;
            _maxInnerRadius = maxInnerRadius;
            _openSeconds = openSeconds;
            _swirl = swirl;
            _group = new DiveRockGroup(center, receivers);
        }

        public bool IsOver => _seconds >= _openSeconds + _swirl.CalmSeconds;

        public void Step(IReadOnlyList<DiveAsteroidHealth> rocks, HashSet<Rigidbody> taken, float deltaTime) {
            _seconds += deltaTime;
            DropGone(taken);
            if (_seconds < _openSeconds) {
                CatchNew(rocks, taken);
                for (int i = 0; i < _held.Count; i++)
                    _held[i].Lead(_center, _reach, _maxInnerRadius, deltaTime);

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
            for (int i = 0; i < rocks.Count; i++) {
                DiveAsteroidHealth rock = rocks[i];
                if (rock == null || rock.IsAlive == false || rock.IsUnbreakable || IsTouched(rock.transform) == false
                    || rock.TryGetComponent(out Rigidbody body) == false || body.isKinematic || taken.Add(body) == false)
                    continue;

                DiveHeldRock held = new(rock, body, _swirl, _center, Vector3.up);
                rock.Rest.ServerKeepAwake(_openSeconds + _swirl.CalmSeconds + 1f - _seconds);
                _held.Add(held);
                _group.Add(body);
            }
        }

        private bool IsTouched(Transform rock) {
            float reach = _reach + rock.localScale.x * 0.5f;
            return (rock.position - _center).sqrMagnitude <= reach * reach;
        }

        private void DropGone(HashSet<Rigidbody> taken) {
            for (int i = _held.Count - 1; i >= 0; i--) {
                if (_held[i].IsThere)
                    continue;

                _held[i].LetGo();
                taken.Remove(_held[i].Body);
                _group.Forget(_held[i].Body);
                _held.RemoveAt(i);
            }
        }

        private void Close() {
            _isClosed = true;
            _group.End();
        }
    }
}
