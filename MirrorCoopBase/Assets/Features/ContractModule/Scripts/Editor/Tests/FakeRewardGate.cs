using System;
using Features.PoiChallengeModule;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // A point's dome as a test opens it: open on Open, and Open again fires its event again (a broken gate) so a test
    // can show the card is still laid out only once.
    public sealed class FakeRewardGate : IPoiRewardGate {
        public bool IsServerOpen { get; private set; }
        public Pose RewardPose => Pose.identity;

        public event Action OnServerOpened;

        public void Open() {
            IsServerOpen = true;
            OnServerOpened?.Invoke();
        }
    }
}
