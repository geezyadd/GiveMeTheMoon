using System;
using Features.CutsceneModule;
using Features.DioramaModule.Stand;
using Features.GrabModule.Scripts;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Level {
    // Using it (the television or its pad) looks into the level from above and gives the player the hand that moves
    // things there, once the camera has shown the prize. The interact button leads back out.
    public sealed class DioramaLevelWatch : InteractableBase {
        [SerializeField] private DioramaTravel _travel;
        [SerializeField] private DioramaWatchHand _hand;
        [Tooltip("Closed until this cutscene is over. Empty = always open.")]
        [SerializeField] private NetworkCutscene _openAfter;
        [Tooltip("Closed while this stand's level is off. Empty = the level is there whenever this is.")]
        [SerializeField] private DioramaStand _stand;

        private IInputService _input;
        private bool _isWatching;
        private bool _hasHand;

        [Inject]
        private void InjectDependencies(IInputService input) =>
            _input = input;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            (_stand == null || _stand.IsLevelOn) && (_openAfter == null || _openAfter.IsOver);

        // Never sent: every player looks on their own.
        public override void OwnerUse(Action send) {
            if (_travel.CanBegin)
                _travel.Begin(DioramaRoute.Look(BeginWatching, () => _isWatching == false));
        }

        private void Update() {
            if (_isWatching == false || _hasHand || _travel.IsOnTour)
                return;

            _hasHand = true;
            _hand.Begin();
        }

        private void OnDisable() =>
            StopWatching();

        private void BeginWatching() {
            _isWatching = true;
            _input.Grab.Performed += StopWatching;
        }

        private void StopWatching() {
            if (_isWatching == false)
                return;

            _isWatching = false;
            _input.Grab.Performed -= StopWatching;
            _hasHand = false;
            _hand.End();
        }
    }
}
