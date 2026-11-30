using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Sources {
    // The active contract's points on the sonar, whatever their distance (their kinds show beyond the range): an open
    // point with its variant's kind, a done one with its done kind; a closed point (the parcel point before it opens,
    // or a point not placed yet) is not shown.
    public sealed class ContractPoiSonarContactSource : ISonarContactSource {
        private const string POI_ID_PREFIX = "poi:";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IPoiVariantLookup _poiVariantLookup;

        public ContractPoiSonarContactSource(IReadOnlyActiveContractModel activeContractModel, IPoiVariantLookup poiVariantLookup) {
            _activeContractModel = activeContractModel;
            _poiVariantLookup = poiVariantLookup;
        }

        public void CollectContacts(Vector3 center, float radius, List<SonarContact> results) {
            if (_activeContractModel.IsAvailable == false)
                return;

            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                if (TryCreateContact(i, states[i], out SonarContact contact))
                    results.Add(contact);
            }
        }

        public bool TryGetContact(string contactId, out SonarContact contact) {
            contact = default;
            if (_activeContractModel.IsAvailable == false || TryParseIndex(contactId, out int index) == false)
                return false;

            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            return index >= 0 && index < states.Count && TryCreateContact(index, states[index], out contact);
        }

        private bool TryCreateContact(int index, ContractPoiState state, out SonarContact contact) {
            contact = default;
            if (_poiVariantLookup.TryGetVariant(state.VariantId, out PoiVariantDefinition variant) == false)
                return false;

            SonarContactKind kind = state.Status switch {
                ContractPoiStatus.Open => variant.SonarKind,
                ContractPoiStatus.Done or ContractPoiStatus.Loaded => variant.DoneSonarKind,
                _ => null
            };
            if (kind == null)
                return false;

            contact = new SonarContact(POI_ID_PREFIX + index, kind, state.Position, variant.ZoneRadius);
            return true;
        }

        private static bool TryParseIndex(string contactId, out int index) {
            index = 0;
            return contactId != null && contactId.StartsWith(POI_ID_PREFIX) && int.TryParse(contactId.Substring(POI_ID_PREFIX.Length), out index);
        }
    }
}
