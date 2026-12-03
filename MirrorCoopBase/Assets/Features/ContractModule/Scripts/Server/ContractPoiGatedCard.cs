using System;
using Features.PoiChallengeModule;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: a point's card waiting under its reward gate (the dome). The point's challenge opens the gate; then the
    // card is laid out once in its slot and handed on (to ContractCards, which lays a lost one out again while the gate
    // stays open). Until then the point has no card and cannot be done.
    public sealed class ContractPoiGatedCard {
        private readonly IPoiRewardGate _gate;
        private readonly Func<GameObject> _layOut;
        private readonly Action<GameObject> _onLaidOut;

        private bool _isWatching;

        public ContractPoiGatedCard(IPoiRewardGate gate, Func<GameObject> layOut, Action<GameObject> onLaidOut) {
            _gate = gate;
            _layOut = layOut;
            _onLaidOut = onLaidOut;
        }

        public void Watch() {
            if (_gate.IsServerOpen) {
                LayOut();
                return;
            }

            _isWatching = true;
            _gate.OnServerOpened += OnGateOpened;
        }

        public void Release() {
            if (_isWatching == false)
                return;

            _isWatching = false;
            _gate.OnServerOpened -= OnGateOpened;
        }

        private void LayOut() =>
            _onLaidOut(_layOut());

        private void OnGateOpened() {
            Release();
            LayOut();
        }
    }
}
