using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Network;
using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShipModule.Scripts.Hull;
using Features.WatcherModule.Core;
using UnityEngine;

namespace Features.WatcherModule.Server {
    // Server: what the watchers see of the run: the cruising ship, its solid part in ship space (the hull volume's box
    // cut at the deck's surface) and the contract's parcel crate (where it lies in ship space, whether it is on board).
    public sealed class WatcherShipSenses : IWatcherShipSenses {
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractParcelSource _contractParcelSource;

        public bool IsCruising =>
            _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise && _shipRunBindingModel.Ship != null;

        public WatcherShipSenses(IShipRunBindingModel shipRunBindingModel, IReadOnlyShipRunModel shipRunModel,
                                 IReadOnlyActiveContractModel activeContractModel, IContractParcelSource contractParcelSource) {
            _shipRunBindingModel = shipRunBindingModel;
            _shipRunModel = shipRunModel;
            _activeContractModel = activeContractModel;
            _contractParcelSource = contractParcelSource;
        }

        public bool TryGetShip(out ShipBase ship) {
            ship = _shipRunBindingModel.Ship;
            return ship != null;
        }

        public bool TryGetObstacle(out WatcherHullObstacle hull) {
            hull = default;
            if (TryGetShip(out ShipBase ship) == false || ship.HullVolume == null)
                return false;

            IReadOnlyList<ShipHullBox> boxes = ship.HullVolume.Boxes;
            if (boxes.Count == 0)
                return false;

            ShipHullBox box = ShipHullBox.Enclose(boxes);
            Vector3 top = box.Center + Vector3.up * box.HalfExtents.y;
            float deckTop = ship.DeckGeometry != null && ship.DeckGeometry.TryGetDeckSurfaceY(box.Center, out float surfaceY) ? surfaceY : top.y;
            hull = WatcherHullObstacle.FromHullBox(box.Center, box.HalfExtents, deckTop);
            return true;
        }

        public bool TryGetParcel(out Grabbable parcel, out Vector3 shipLocalPosition, out bool isOnBoard) {
            parcel = null;
            shipLocalPosition = Vector3.zero;
            isOnBoard = false;
            if (TryGetShip(out ShipBase ship) == false || _contractParcelSource.TryGetParcel(out ContractParcel crate) == false)
                return false;

            parcel = crate.Grabbable;
            shipLocalPosition = ship.transform.InverseTransformPoint(crate.transform.position);
            isOnBoard = _activeContractModel.IsAvailable && _activeContractModel.ParcelState == ContractParcelState.OnBoard;
            return parcel != null;
        }
    }
}
