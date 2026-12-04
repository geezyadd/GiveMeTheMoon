using System;
using Features.CustomizationModule.Scripts.Core;
using Features.GrabModule.Scripts;
using Mirror;
using Zenject;

namespace Features.CustomizationModule.Scripts.Network {
    // The lobby's mirror stand: E on it opens the customization window on the presser's own peer; nothing goes to
    // the server (the pick itself travels through the player's PlayerAppearance). The window closes with the mirror.
    public sealed class CustomizationMirror : InteractableBase {
        private CustomizationWindowModel _customizationWindowModel;

        [Inject]
        private void InjectDependencies(CustomizationWindowModel customizationWindowModel) =>
            _customizationWindowModel = customizationWindowModel;

        public override void OnStopClient() =>
            _customizationWindowModel.Close();

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _customizationWindowModel.IsOpen == false;

        public override void OwnerUse(Action send) =>
            _customizationWindowModel.Open();
    }
}
