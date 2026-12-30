using System.Collections.Generic;
using Features.DiveModule.Binding;
using Features.DiveModule.BlackHole;
using Features.DiveModule.Leading;
using Features.DiveModule.Pooling;
using Features.ExplosionModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.RopedHole {
    // Server: the ropes of one roped hole haul the rocks they caught onto orbits round it. The rocks do not strike each
    // other; once it is over the hole takes them as they fly.
    internal sealed class DiveRopeHaul {
        private sealed class Rock {
            public DiveAsteroidHealth Health;
            public DiveRockTicket Ticket;
            public Rigidbody Body;
            public DiveAsteroid Asteroid;
            public Vector3 FirstVelocity;
            public Vector3 First;
            public Vector3 Target;
            public Vector3 LastVelocity;

            public bool IsThere => Ticket.IsThere && Health.IsAlive && Body.isKinematic == false;
        }

        private readonly List<Rock> _rocks = new();
        private readonly DiveBindingSlamShape _shape;
        private readonly DiveBlackHoleSwirl _swirl;
        private readonly DiveRockGroup _group;
        private readonly Vector2 _orbitMeters;
        private readonly float _reach;
        private float _seconds;
        private bool _isHauling;

        // orbitMeters: how far from the centre the nearest and the farthest rock is brought.
        public DiveRopeHaul(Vector3 center, float reach, Vector2 orbitMeters, List<DiveAsteroidHealth> caught,
            DiveBindingSlamShape shape, DiveBlackHoleSwirl swirl, IExplosionReceiverRegistry receivers) {
            Center = center;
            _reach = reach;
            _orbitMeters = orbitMeters;
            _shape = shape;
            _swirl = swirl;
            _group = new DiveRockGroup(center, receivers);
            foreach (DiveAsteroidHealth rock in caught)
                Take(rock);
        }

        public Vector3 Center { get; }
        public bool IsOver => _seconds >= _shape.BlowTime;

        public void Step(float deltaTime) {
            if (_seconds < _shape.TugStart)
                HoldBack();
            else
                Haul(deltaTime);

            _seconds += deltaTime;
        }

        public void LetGo() {
            _group.End();
            foreach (Rock rock in _rocks)
                if (rock.Ticket.IsThere && rock.Asteroid != null)
                    rock.Asteroid.ServerReleaseSpin();

            _rocks.Clear();
        }

        private void Take(DiveAsteroidHealth health) {
            if (health.TryGetComponent(out Rigidbody body) == false || body.isKinematic)
                return;

            Rock rock = new() { Health = health, Ticket = new DiveRockTicket(health), Body = body, FirstVelocity = body.linearVelocity };
            if (body.TryGetComponent(out rock.Asteroid))
                rock.Asteroid.ServerHoldSpin();

            _group.Add(body);
            _rocks.Add(rock);
        }

        // The ropes bite: the rocks stop drifting.
        private void HoldBack() {
            foreach (Rock rock in _rocks)
                if (rock.IsThere)
                    rock.Body.linearVelocity = rock.FirstVelocity * (1f - Mathf.Clamp01(_seconds / _shape.TugStart));
        }

        private void Haul(float deltaTime) {
            if (_isHauling == false)
                Aim();

            float next = _seconds - _shape.TugStart + deltaTime;
            foreach (Rock rock in _rocks) {
                if (rock.IsThere == false)
                    continue;

                Vector3 offset = DiveHaulPath.OffsetAt(rock.First, rock.Target, rock.LastVelocity, next, _shape.TugSeconds);
                rock.Body.linearVelocity = Vector3.ClampMagnitude((offset - (rock.Body.position - Center)) / deltaTime,
                    _shape.MaxTugSpeed);
            }

            // It leaves the ropes with the orbit's velocity, whatever the last step was.
            if (next >= _shape.TugSeconds)
                foreach (Rock rock in _rocks)
                    if (rock.IsThere)
                        rock.Body.linearVelocity = rock.LastVelocity;
        }

        private void Aim() {
            _isHauling = true;
            foreach (Rock rock in _rocks) {
                if (rock.IsThere == false)
                    continue;

                rock.First = rock.Body.position - Center;
                float distance = rock.First.magnitude;
                float orbit = Mathf.Min(distance, Mathf.Lerp(_orbitMeters.x, _orbitMeters.y, distance / _reach));
                Vector3 axis = _swirl.OrbitAxis(rock.First, Vector3.up, Random.onUnitSphere);
                rock.Target = DiveHaulPath.TargetOf(rock.First, axis, orbit);
                rock.LastVelocity = _swirl.VelocityAt(rock.Target, axis, rock.Health.transform.localScale.x, _reach, orbit);
            }
        }
    }
}
