using System;
using UnityEngine;

namespace Features.PoiChallengeModule {
    // What keeps a point's reward until its challenge is done (the dome): whoever lays the reward out (the contract's
    // card, the lobby's test item) waits for it to open on the server.
    public interface IPoiRewardGate {
        // The server only: the gate is fully open and the reward may be laid out.
        public bool IsServerOpen { get; }

        // Where the reward lies once the gate is open.
        public Pose RewardPose { get; }

        // The server only, once, when the gate is fully open.
        public event Action OnServerOpened;
    }
}
