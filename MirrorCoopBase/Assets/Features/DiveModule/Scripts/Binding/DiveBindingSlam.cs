using System.Collections.Generic;
using Features.DiveModule.Leading;
using Features.ExplosionModule.Contracts;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // Server: one binding bomb's blow on the rocks it gripped. They wait for the ropes to go taut, are jerked in and strike
    // each other at once, take the damage, and those still whole bounce back the way they came.
    internal sealed class DiveBindingSlam {
        // The rocks are clear of each other this long after the bounce began, seconds.
        private const float PASSING_SECONDS = 0.3f;

        private sealed class Rock {
            public DiveAsteroidHealth Health;
            public Rigidbody Body;
            public DiveAsteroid Asteroid;
            public Vector3 First;
            public Vector3 Target;
            public Vector3 FirstVelocity;
            public Vector3 Spin;
            public float Size;

            public bool IsThere => Health != null && Health.IsAlive && Body != null && Body.isKinematic == false;
        }

        private readonly List<Rock> _rocks = new();
        private readonly DiveBindingSlamShape _shape;
        private readonly DiveRockGroup _group;
        private readonly Vector3 _center;
        private readonly float _damage;
        private float _seconds;
        private bool _isJerked;
        private bool _isStruck;
        private bool _isGroupOver;

        public DiveBindingSlam(Vector3 center, List<DiveAsteroidHealth> gripped, DiveBindingSlamShape shape, float damage,
            IExplosionReceiverRegistry receivers) {
            _center = center;
            _shape = shape;
            _damage = damage;
            _group = new DiveRockGroup(center, receivers);
            for (int i = 0; i < gripped.Count; i++)
                Take(gripped[i]);
        }

        public bool IsOver => _seconds >= _shape.Seconds;

        public void Step(float deltaTime) {
            if (_seconds < _shape.TugStart)
                HoldBack();
            else if (_seconds < _shape.BounceStart)
                Tug(deltaTime);
            else
                Bounce(deltaTime);

            _seconds += deltaTime;
        }

        public void LetGo() {
            EndGroup();
            foreach (Rock rock in _rocks)
                if (rock.Asteroid != null)
                    rock.Asteroid.ServerReleaseSpin();

            _rocks.Clear();
        }

        private void Take(DiveAsteroidHealth health) {
            if (health.TryGetComponent(out Rigidbody body) == false || body.isKinematic)
                return;

            Rock rock = new() {
                Health = health, Body = body, Size = health.transform.localScale.x, FirstVelocity = body.linearVelocity
            };
            if (body.TryGetComponent(out rock.Asteroid))
                rock.Asteroid.ServerHoldSpin();

            health.Rest.ServerKeepAwake(_shape.Seconds + 1f);
            _group.Add(body);
            _rocks.Add(rock);
        }

        // The ropes bite: the rocks stop drifting.
        private void HoldBack() {
            foreach (Rock rock in _rocks)
                if (rock.IsThere)
                    rock.Body.linearVelocity = rock.FirstVelocity * (1f - Mathf.Clamp01(_seconds / _shape.TugStart));
        }

        private void Tug(float deltaTime) {
            if (_isJerked == false)
                AimAtEachOther();

            foreach (Rock rock in _rocks)
                if (rock.IsThere)
                    rock.Body.linearVelocity = DiveBindingTug.VelocityAt(rock.First, rock.Target, rock.Body.position - _center,
                        _seconds - _shape.TugStart, deltaTime, _shape.TugSeconds, _shape.MaxTugSpeed);
        }

        private void AimAtEachOther() {
            _isJerked = true;
            _rocks.RemoveAll(rock => rock.IsThere == false);
            Vector3[] offsets = new Vector3[_rocks.Count];
            float[] radii = new float[_rocks.Count];
            for (int i = 0; i < _rocks.Count; i++) {
                offsets[i] = _rocks[i].Body.position - _center;
                radii[i] = _shape.RadiusOf(_rocks[i].Size);
            }

            Vector3[] targets = DiveBindingHuddle.Targets(offsets, radii, _shape.OrbRadius);
            for (int i = 0; i < _rocks.Count; i++) {
                _rocks[i].First = offsets[i];
                _rocks[i].Target = targets[i];
            }
        }

        private void Bounce(float deltaTime) {
            if (_isStruck == false)
                Strike();

            float seconds = _seconds - _shape.BounceStart;
            if (seconds >= PASSING_SECONDS)
                EndGroup();

            float brake = _shape.BrakeOver(deltaTime);
            foreach (Rock rock in _rocks) {
                if (rock.IsThere == false)
                    continue;

                rock.Body.linearVelocity *= brake;
                rock.Body.angularVelocity = rock.Spin * _shape.SpinLeftAt(seconds);
            }
        }

        private void Strike() {
            _isStruck = true;
            foreach (Rock rock in _rocks) {
                if (rock.IsThere == false)
                    continue;

                Vector3 back = rock.Target.normalized;
                rock.Body.linearVelocity = back * _shape.BrokenSpeed;
                rock.Health.ServerReceiveHit(new WeaponHit(rock.Health.TargetId, rock.Body.position - back * (rock.Size * 0.5f),
                    back, _damage, default, "binding-bomb"));
                if (rock.IsThere == false)
                    continue;

                rock.Body.linearVelocity = back * _shape.BounceSpeedOf(rock.Size);
                rock.Spin = Vector3.Cross(back, Random.onUnitSphere).normalized * _shape.BounceSpinOf(rock.Size);
            }
        }

        private void EndGroup() {
            if (_isGroupOver)
                return;

            _isGroupOver = true;
            _group.End();
        }
    }
}
