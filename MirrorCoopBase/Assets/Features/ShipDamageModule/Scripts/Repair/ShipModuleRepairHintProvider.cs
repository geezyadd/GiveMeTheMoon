using System;
using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HintModule.Contracts;
using Features.ShipModule.Scripts.Contracts;
using UnityEngine;

namespace Features.ShipDamageModule.Scripts.Repair {
    // A broken module says why it cannot be used: any hint of its socket (a seat) asks for the wrench instead. When the
    // repair itself is under the crosshair its own hints are shown.
    public sealed class ShipModuleRepairHintProvider : IHintStateProvider {
        private readonly IShipModuleCondition _shipModuleCondition;
        private readonly HoveredInteractableModel _hoveredInteractableModel;

        public ShipModuleRepairHintProvider(IShipModuleCondition shipModuleCondition, HoveredInteractableModel hoveredInteractableModel) {
            _shipModuleCondition = shipModuleCondition;
            _hoveredInteractableModel = hoveredInteractableModel;
        }

        public event Action OnStateChanged {
            add => _shipModuleCondition.OnConditionChanged += value;
            remove => _shipModuleCondition.OnConditionChanged -= value;
        }

        public bool TrySelect(InteractionHint hint, List<HintType> selected) {
            ShipModuleRepairInteractable repair = hint.GetComponentInParent<ShipModuleRepairInteractable>();
            if (repair == null || repair.NeedsRepair == false || IsRepairHovered(repair))
                return false;

            selected.Add(HintType.NeedsWrench);
            return true;
        }

        private bool IsRepairHovered(ShipModuleRepairInteractable repair) =>
            _hoveredInteractableModel.TryGetCurrent(out Component source, out _) && source == repair;
    }
}
