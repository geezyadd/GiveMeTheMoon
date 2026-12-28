using Features.BehaviourTreeModule;
using Features.DiveModule.Death;
using Features.DroneModule.Flight;
using Features.DroneModule.Look;
using UnityEngine;

namespace Features.DroneModule.Collector {
    // What a collector drone does, step by step, for its tree: picks the nearest crystals hanging in space (those that
    // did not fit a pocket, a dead player's), flies there and takes as many as it has room for, goes on to the next ones
    // until it is full or nothing is left, carries them to the trader and sells them for the crew.
    public sealed class CollectorDroneBrain {
        private const float TAKE_METERS = 3f;
        private const float SELL_METERS = 1.5f;

        private readonly DiveDrone _drone;
        private readonly DroneHangar _hangar;
        private int _dropId = -1;
        private Vector3 _dropPoint;
        private int _carried;
        private long _worth;

        public CollectorDroneBrain(DiveDrone drone, DroneHangar hangar) {
            _drone = drone;
            _hangar = hangar;
        }

        // Full, or nothing more to fetch.
        public bool IsTimeToSell() =>
            _carried > 0 && (_carried >= _hangar.CollectorCapacity || TryFindDrop(out _) == false);

        public BtStatus PickDrop(float deltaTime) {
            Release();
            if (TryFindDrop(out DiveCrystalDrop drop) == false)
                return BtStatus.Failure;

            _dropId = drop.Id;
            _dropPoint = drop.Point;
            _hangar.Claims.Claim(_dropId);
            return BtStatus.Success;
        }

        public BtStatus FlyToDrop(float deltaTime) {
            switch (_drone.FlyTo(new DroneTarget(_dropPoint, TAKE_METERS), deltaTime)) {
                case DroneFlightState.Arrived:
                    return BtStatus.Success;
                case DroneFlightState.Unreachable:
                    _hangar.ServerLeaveAlone(_dropId);
                    Release();
                    return BtStatus.Failure;
                default:
                    return BtStatus.Running;
            }
        }

        public BtStatus TakeDrop(float deltaTime) {
            int taken = _hangar.ServerTakeDrop(_dropId, _hangar.CollectorCapacity - _carried, _drone.netId, out long worth);
            Release();
            if (taken <= 0)
                return BtStatus.Failure;

            _carried += taken;
            _worth += worth;
            _drone.ServerShowCargo(_carried >= _hangar.CollectorCapacity ? DroneCargoLevel.Full : DroneCargoLevel.Half);
            return BtStatus.Success;
        }

        public BtStatus Sell(float deltaTime) {
            if (_drone.FlyTo(new DroneTarget(_hangar.SellPoint, SELL_METERS), deltaTime) != DroneFlightState.Arrived)
                return BtStatus.Running;

            _hangar.ServerSell(_worth);
            _carried = 0;
            _worth = 0;
            _drone.ServerShowCargo(DroneCargoLevel.Empty);
            return BtStatus.Success;
        }

        public BtStatus Idle(float deltaTime) {
            _drone.Hover(_hangar.CollectorIdlePoint, 6f, deltaTime);
            return BtStatus.Running;
        }

        // The nearest drop nobody else is on its way to.
        private bool TryFindDrop(out DiveCrystalDrop nearest) {
            nearest = default;
            bool isFound = false;
            float bestSquared = float.MaxValue;
            float searchSquared = _hangar.SearchMeters * _hangar.SearchMeters;
            foreach (DiveCrystalDrop drop in _hangar.Drops) {
                bool isOthers = drop.Id != _dropId && _hangar.Claims.IsClaimed(drop.Id);
                if (isOthers || (drop.Point - _hangar.Home).sqrMagnitude > searchSquared)
                    continue;

                float squared = (drop.Point - _drone.Position).sqrMagnitude;
                if (squared >= bestSquared)
                    continue;

                bestSquared = squared;
                nearest = drop;
                isFound = true;
            }

            return isFound;
        }

        private void Release() {
            if (_dropId >= 0)
                _hangar.Claims.Release(_dropId);
            _dropId = -1;
        }
    }
}
