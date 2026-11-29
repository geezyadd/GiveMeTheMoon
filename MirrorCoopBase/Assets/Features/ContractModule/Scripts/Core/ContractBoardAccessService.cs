using System;
using Features.ContractModule.Scripts.Configurations;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // One place that decides whether a player may use a board: opening the window, keeping it open and sending a
    // request differ only in the allowed distance.
    public sealed class ContractBoardAccessService : IContractBoardAccessService {
        private readonly ContractBoardConfiguration _contractBoardConfiguration;
        private readonly IContractBoardAccessRule _contractBoardAccessRule;

        public ContractBoardAccessService(
            ContractBoardConfiguration contractBoardConfiguration,
            IContractBoardAccessRule contractBoardAccessRule) {
            _contractBoardConfiguration = contractBoardConfiguration;
            _contractBoardAccessRule = contractBoardAccessRule;
        }

        public ContractBoardAccessStatus Evaluate(Vector3 playerPosition, bool isAlive, Vector3 boardPosition, ContractBoardAccessRange range) =>
            _contractBoardAccessRule.Evaluate(isAlive, Vector3.Distance(playerPosition, boardPosition), ReadMaxDistance(range));

        private float ReadMaxDistance(ContractBoardAccessRange range) =>
            range switch {
                ContractBoardAccessRange.Open => _contractBoardConfiguration.OpenDistance,
                ContractBoardAccessRange.KeepOpen => _contractBoardConfiguration.KeepOpenDistance,
                ContractBoardAccessRange.Request => _contractBoardConfiguration.RequestDistance,
                _ => throw new ArgumentOutOfRangeException(nameof(range), range, null)
            };
    }
}
