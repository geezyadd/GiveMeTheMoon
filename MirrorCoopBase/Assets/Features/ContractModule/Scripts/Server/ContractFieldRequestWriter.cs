using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.FlightFieldModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: tells the flight field which points of interest the next field must place, one request per contract
    // point with its variant's clear radius, in the contract's order (the field answers in the same order; the
    // observatories are kept in different parts of it), and for a constellation chain the constellations' directions and the contract's hop length.
    public sealed class ContractFieldRequestWriter : IContractFieldRequestWriter {
        private readonly FieldPoiRequestModel _fieldPoiRequestModel;
        private readonly IPoiVariantLookup _poiVariantLookup;
        private readonly IContractConstellations _contractConstellations;
        private readonly List<FieldPoiRequest> _requests = new();

        public ContractFieldRequestWriter(FieldPoiRequestModel fieldPoiRequestModel, IPoiVariantLookup poiVariantLookup,
                                          IContractConstellations contractConstellations) {
            _fieldPoiRequestModel = fieldPoiRequestModel;
            _poiVariantLookup = poiVariantLookup;
            _contractConstellations = contractConstellations;
        }

        public void Write(IReadOnlyList<ContractPoiState> points, ContractDefinition contract) {
            _requests.Clear();
            foreach (ContractPoiState point in points) {
                if (_poiVariantLookup.TryGetVariant(point.VariantId, out PoiVariantDefinition variant) == false) {
                    Debug.LogError($"[Contract] POI variant '{point.VariantId}' is not in the catalog: the field gets no points.");
                    _fieldPoiRequestModel.Clear();
                    return;
                }

                _requests.Add(new FieldPoiRequest(variant.ClearRadius, point.Role == ContractPoiRole.Observatory));
            }

            bool isChain = contract != null && contract.IsConstellationChain && _requests.Count > 0;
            _fieldPoiRequestModel.SetRequests(_requests, isChain ? new FieldPoiChain(_contractConstellations.Directions, contract.HopMeters) : FieldPoiChain.None);
        }
    }
}
