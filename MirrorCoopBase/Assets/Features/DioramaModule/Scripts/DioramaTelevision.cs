using System;
using Features.CutsceneModule;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule {
    // The television in the world: using it lets the local player look inside. Each player looks on their own, so the use
    // is never sent to the server.
    public sealed class DioramaTelevision : InteractableBase {
        [SerializeField] private DioramaVisit _visit;
        [Tooltip("Closed until this cutscene is over, so the two do not want the camera at once. Empty = always open.")]
        [SerializeField] private NetworkCutscene _openAfter;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _visit.CanEnter && (_openAfter == null || _openAfter.IsOver);

        public override void OwnerUse(Action send) =>
            _visit.Enter();
    }
}
