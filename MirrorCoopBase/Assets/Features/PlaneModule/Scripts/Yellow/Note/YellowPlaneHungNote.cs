using System;
using Features.GrabModule.Scripts;
using Mirror;
using Zenject;

namespace Features.PlaneModule.Yellow.Note {
    // The read note on the shop: E opens its picture again, for the presser alone; nothing goes to the server.
    public sealed class YellowPlaneHungNote : InteractableBase {
        private YellowPlaneNoteWindowModel _window;

        [Inject]
        private void InjectDependencies(YellowPlaneNoteWindowModel window) =>
            _window = window;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _window.IsOpen == false;

        public override void OwnerUse(Action send) =>
            _window.Open();
    }
}
