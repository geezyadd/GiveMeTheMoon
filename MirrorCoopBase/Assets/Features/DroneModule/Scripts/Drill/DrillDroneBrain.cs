using Features.BehaviourTreeModule;
using Features.DiveModule;
using UnityEngine;

namespace Features.DroneModule.Drill {
    // What a drill drone does, step by step, for its tree: picks the nearest rock it may take, flies to it, drills it
    // until it breaks. The crystals go as from any broken rock (to the player nearest to it).
    public sealed class DrillDroneBrain {
        // The drone's rock stays an object this long after the drone was last busy with it.
        private const float KEEP_AWAKE_SECONDS = 3f;

        private readonly DiveDrone _drone;
        private readonly DroneHangar _hangar;
        private DiveAsteroidHealth _rock;
        private float _untilStrike;

        public DrillDroneBrain(DiveDrone drone, DroneHangar hangar) {
            _drone = drone;
            _hangar = hangar;
        }

        public BtStatus PickRock(float deltaTime) {
            Release();
            float maxHealth = _hangar.DrillMaxHealth;
            float bestSquared = _hangar.SearchMeters * _hangar.SearchMeters;
            foreach (DiveAsteroidHealth rock in _hangar.Rocks.Rocks) {
                if (rock == null || rock.IsAlive == false || rock.IsUnbreakable || rock.Health > maxHealth
                    || _hangar.Claims.IsClaimed(rock) || (rock.transform.position - _hangar.Home).sqrMagnitude > bestSquared * 1.0001f)
                    continue;

                float squared = (rock.transform.position - _drone.Position).sqrMagnitude;
                if (_rock != null && squared >= (_rock.transform.position - _drone.Position).sqrMagnitude)
                    continue;

                _rock = rock;
            }

            // With no player around, the rocks near home are far rocks with no object.
            if (_rock == null)
                _rock = _hangar.FarRocks.ServerWakeNearest(_drone.Position, _hangar.Home, _hangar.SearchMeters, maxHealth);
            if (_rock == null)
                return BtStatus.Failure;

            _rock.Rest.ServerKeepAwake(KEEP_AWAKE_SECONDS);
            _hangar.Claims.Claim(_rock);
            return BtStatus.Success;
        }

        public BtStatus FlyToRock(float deltaTime) {
            if (IsRockGone())
                return Fail();

            _rock.Rest.ServerKeepAwake(KEEP_AWAKE_SECONDS);
            return _drone.FlyTo(_rock.transform.position, ReachOf(_rock), deltaTime) ? BtStatus.Success : BtStatus.Running;
        }

        public BtStatus DrillRock(float deltaTime) {
            if (IsRockGone()) {
                _drone.ServerShowWork(false, default);
                Release();
                return BtStatus.Success;
            }

            _rock.Rest.ServerKeepAwake(KEEP_AWAKE_SECONDS);
            Vector3 point = _rock.transform.position;
            _drone.FlyTo(point, ReachOf(_rock), deltaTime);
            _drone.ServerShowWork(true, point);
            _untilStrike -= deltaTime;
            if (_untilStrike <= 0f) {
                _untilStrike = _hangar.DrillSeconds;
                _rock.ServerDamage(_hangar.DrillDamage);
            }

            return BtStatus.Running;
        }

        public BtStatus Idle(float deltaTime) {
            _drone.ServerShowWork(false, default);
            _drone.Hover(_hangar.Home + Vector3.up * 6f, 8f, deltaTime);
            return BtStatus.Running;
        }

        private bool IsRockGone() =>
            _rock == null || _rock.IsAlive == false;

        private BtStatus Fail() {
            Release();
            return BtStatus.Failure;
        }

        private void Release() {
            _hangar.Claims.Release(_rock);
            _rock = null;
        }

        private static float ReachOf(DiveAsteroidHealth rock) {
            Vector3 scale = rock.transform.lossyScale;
            return Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z)) * 0.6f + 2.5f;
        }
    }
}
