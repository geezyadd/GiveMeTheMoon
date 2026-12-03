using System;
using System.Collections.Generic;
using Features.PoiChallengeModule;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // The fake cards' plates as a test answers them: the guess opens the gate with a constellation; the cards handed
    // to the guesser are recorded.
    public sealed class FakeGuessRewardGate : IPoiGuessRewardGate {
        private readonly List<GameObject> _handedOver = new();

        public bool IsServerOpen { get; private set; }
        public Pose RewardPose => new(new Vector3(4f, 1f, 2f), Quaternion.identity);
        public string GuessedConstellationId { get; private set; }
        public IReadOnlyList<GameObject> HandedOver => _handedOver;

        public event Action OnServerOpened;

        public void Guess(string constellationId) {
            GuessedConstellationId = constellationId;
            IsServerOpen = true;
            OnServerOpened?.Invoke();
        }

        public void ServerHandOver(GameObject reward) =>
            _handedOver.Add(reward);
    }
}
