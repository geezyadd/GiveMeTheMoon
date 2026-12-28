using System.Collections.Generic;
using Features.DiveModule;
using Features.ScreenShakeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // The hull of an armoured plane as a weapon. The pilot's peer flies it, so it decides at once whether the plane goes on
    // through a rock, knocks it away (PlaneKnock) or slides along it, by the rock's synced health; the server takes the health off.
    public sealed class PlaneRam : NetworkBehaviour {
        // How far ahead a rock it breaks is broken, in physics steps: touched first, it would hold the plane up for a frame.
        private const float STEPS_AHEAD = 2f;

        [SerializeField] private PlayerPlane _plane;
        [SerializeField] private PlaneKnock _knock;

        // Broken here; on a client they are still there until the server removes them.
        private readonly HashSet<DiveAsteroidHealth> _broken = new();

        private PlaneDamageSettings _damage;
        private IScreenShakeService _screenShake;
        private DiveAsteroidHealth _lastRock;
        private float _lastTime = float.NegativeInfinity;
        private float _lastBreakTime = float.NegativeInfinity;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, IScreenShakeService screenShake) {
            _damage = configuration.Damage;
            _screenShake = screenShake;
        }

        private void FixedUpdate() {
            PlaneVehicle vehicle = _plane.Vehicle;
            if (isOwned == false || _plane.IsInPlane == false || vehicle == null || vehicle.Body.isKinematic || _plane.Model.Ram.IsArmoured == false)
                return;

            Vector3 velocity = vehicle.Body.linearVelocity;
            float ahead = velocity.magnitude * Time.fixedDeltaTime * STEPS_AHEAD;
            foreach (RaycastHit hit in vehicle.Body.SweepTestAll(velocity.normalized, ahead, QueryTriggerInteraction.Ignore))
                BreakAhead(vehicle, hit, velocity);
        }

        private void BreakAhead(PlaneVehicle vehicle, RaycastHit hit, Vector3 velocity) {
            DiveAsteroidHealth rock = hit.collider.GetComponentInParent<DiveAsteroidHealth>();
            if (rock == null)
                return;

            var contact = new PlaneContact(true, null, hit.collider, hit.point, hit.normal, velocity);
            bool isSmall = PlaneHitRule.IsSmall(rock.transform.localScale.x, rock.IsUnbreakable, _damage);
            float boostShare = _plane.Model.Flight.BoostShareAt(contact.Speed);
            // A sweep that starts inside a thing knows no point on it.
            Vector3 point = hit.distance > 0f ? hit.point : hit.collider.bounds.ClosestPoint(vehicle.transform.position);
            switch (ResultOf(contact, rock, isSmall, boostShare)) {
                case PlaneRamResult.Break:
                    Break(vehicle, rock, isSmall, point, boostShare);
                    break;
                case PlaneRamResult.Knock:
                    Knock(vehicle, rock, point, velocity);
                    break;
            }
        }

        // The pilot's peer. The rock: null for something that is not one. False: the hit is a usual one.
        public bool TryRam(PlaneVehicle vehicle, PlaneContact contact, DiveAsteroidHealth rock, bool isSmall) {
            PlaneRamSettings ram = _plane.Model.Ram;
            if (ram.IsArmoured == false)
                return false;

            bool canBreak = rock != null && rock.IsUnbreakable == false;
            float boostShare = _plane.Model.Flight.BoostShareAt(contact.Speed);
            PlaneRamResult result = ResultOf(contact, rock, isSmall, boostShare);
            if (result == PlaneRamResult.None)
                return false;

            if (result == PlaneRamResult.Break) {
                Break(vehicle, rock, isSmall, contact.Point, boostShare);
                return true;
            }

            if (result == PlaneRamResult.Knock) {
                Knock(vehicle, rock, contact.Point, vehicle.DrivenVelocity);
                return true;
            }

            vehicle.Slide(contact.Normal, ram.Slide);
            bool isAgain = contact.IsNew == false || (rock != null && rock == _lastRock && Time.time < _lastTime + ram.AgainSeconds);
            if (isAgain || PlaneRamRule.IsHit(contact.DirectSpeed, _damage) == false)
                return true;

            _lastRock = rock;
            _lastTime = Time.time;
            _screenShake.Shake(ram.HitShake);
            if (canBreak)
                CmdRam(rock.netIdentity, contact.Point, boostShare);
            return true;
        }

        private PlaneRamResult ResultOf(PlaneContact contact, DiveAsteroidHealth rock, bool isSmall, float boostShare) {
            PlaneRamSettings ram = _plane.Model.Ram;
            bool isUnbreakable = rock != null && rock.IsUnbreakable;
            bool isLoose = isUnbreakable && rock.transform.localScale.x <= ram.Knock.MaxSize;
            float? health = rock == null || isUnbreakable ? null : rock.Health;
            return PlaneRamRule.Of(health, isSmall, isLoose, contact.DirectSpeed, ram.DamageAt(boostShare), _damage);
        }

        private void Knock(PlaneVehicle vehicle, DiveAsteroidHealth rock, Vector3 point, Vector3 velocity) {
            if (_knock.TryKnock(vehicle, rock, point, velocity))
                ShakeOfBreaking(_plane.Model.Ram, false);
        }

        private void Break(PlaneVehicle vehicle, DiveAsteroidHealth rock, bool isSmall, Vector3 point, float boostShare) {
            vehicle.GoThrough(rock.GetComponentsInChildren<Collider>());
            _broken.RemoveWhere(gone => gone == null);
            if (_broken.Add(rock) == false)
                return;

            ShakeOfBreaking(_plane.Model.Ram, isSmall);
            CmdRam(rock.netIdentity, point, boostShare);
        }

        private void ShakeOfBreaking(PlaneRamSettings ram, bool isSmall) {
            if (isSmall == false && Time.time > _lastBreakTime + ram.BreakShakePause)
                _screenShake.Shake(ram.BreakShake);

            _lastBreakTime = Time.time;
        }

        // The pilot may have left meanwhile: what their plane hit in flight still counts.
        [Command]
        private void CmdRam(NetworkIdentity hit, Vector3 point, float boostShare) {
            PlaneRamSettings ram = _plane.Model.Ram;
            if (ram.IsArmoured == false || hit == null || hit.TryGetComponent(out DiveAsteroidHealth rock) == false)
                return;

            bool isSmall = PlaneHitRule.IsSmall(rock.transform.localScale.x, rock.IsUnbreakable, _damage);
            rock.ServerDamageAt(point, isSmall ? rock.Health : ram.DamageAt(Mathf.Clamp01(boostShare)));
        }
    }
}
