using Features.BehaviourTreeModule;
using Features.DiveModule.Death;
using UnityEngine;

namespace Features.DroneModule.Collector {
    // What a collector drone does, step by step, for its tree: picks the nearest crystals hanging in space (those that
    // did not fit a pocket, a dead player's), flies there and takes them all, carries them to the trader and sells them
    // for the crew.
    public sealed class CollectorDroneBrain {
        private const float TAKE_METERS = 3f;
        private const float SELL_METERS = 5f;

        private readonly DiveDrone _drone;
        private readonly DroneHangar _hangar;
        private int _dropId = -1;
        private Vector3 _dropPoint;
        private long _carried;

        public CollectorDroneBrain(DiveDrone drone, DroneHangar hangar) {
            _drone = drone;
            _hangar = hangar;
        }

        public bool IsCarrying() =>
            _carried > 0;

        public BtStatus PickDrop(float deltaTime) {
            Release();
            float bestSquared = float.MaxValue;
            float searchSquared = _hangar.SearchMeters * _hangar.SearchMeters;
            foreach (DiveCrystalDrop drop in _hangar.Drops) {
                if (_hangar.Claims.IsClaimed(drop.Id) || (drop.Point - _hangar.Home).sqrMagnitude > searchSquared)
                    continue;

                float squared = (drop.Point - _drone.Position).sqrMagnitude;
                if (squared >= bestSquared)
                    continue;

                bestSquared = squared;
                _dropId = drop.Id;
                _dropPoint = drop.Point;
            }

            if (_dropId < 0)
                return BtStatus.Failure;

            _hangar.Claims.Claim(_dropId);
            return BtStatus.Success;
        }

        public BtStatus FlyToDrop(float deltaTime) =>
            _drone.FlyTo(_dropPoint, TAKE_METERS, deltaTime) ? BtStatus.Success : BtStatus.Running;

        public BtStatus TakeDrop(float deltaTime) {
            _carried = _hangar.ServerTakeDrop(_dropId, _drone.netId);
            Release();
            if (_carried <= 0)
                return BtStatus.Failure;

            _drone.ServerShowCargo(true);
            return BtStatus.Success;
        }

        public BtStatus Sell(float deltaTime) {
            if (_drone.FlyTo(_hangar.Trader + Vector3.up * 3f, SELL_METERS, deltaTime) == false)
                return BtStatus.Running;

            _hangar.ServerSell(_carried);
            _carried = 0;
            _drone.ServerShowCargo(false);
            return BtStatus.Success;
        }

        public BtStatus Idle(float deltaTime) {
            _drone.Hover(_hangar.Home + Vector3.up * 8f, 6f, deltaTime);
            return BtStatus.Running;
        }

        private void Release() {
            if (_dropId >= 0)
                _hangar.Claims.Release(_dropId);
            _dropId = -1;
        }
    }
}
