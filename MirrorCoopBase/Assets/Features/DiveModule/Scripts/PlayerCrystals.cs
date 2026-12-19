using Features.CharacterMovableModule.Scripts;
using Features.DiveModule.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The crystals a player carries and has not sold yet, as what the trader pays for them. They live in the per-player
    // PlayerCrystals model, so a rejoin with the same key gets them back. On the owner's peer they go to the HUD counter.
    public sealed class PlayerCrystals : PlayerCrystalsBridge {
        [SerializeField] private CharacterMovableBase _movable;

        private DiveCrystalCountModel _count;

        public long Worth =>
            Bound != null ? Bound.Worth : 0;

        public Vector3 Position =>
            _movable.DrivenBody.Position;

        [Inject]
        private void InjectCount(DiveCrystalCountModel count) =>
            _count = count;

        private void Update() {
            if (isLocalPlayer && Bound != null)
                _count.SetOwned(Bound.Worth);
        }

        [Server]
        public void ServerAdd(long worth) =>
            ServerSetWorth(Worth + worth);

        // Takes this much out of the pocket, or what is left in it, and gives what was taken.
        [Server]
        public long ServerTake(long worth) {
            long taken = System.Math.Min(worth, Worth);
            if (taken > 0)
                ServerSetWorth(Worth - taken);

            return taken;
        }
    }
}
