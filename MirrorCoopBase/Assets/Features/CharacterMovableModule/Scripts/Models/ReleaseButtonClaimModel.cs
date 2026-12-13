namespace Features.CharacterMovableModule.Scripts.Models {
    // The local player's release button (Q) has two users: dropping the item in the hand and letting go of a rope the
    // player looks at. While something claims the button (a rope is aimed at), the inventory leaves the press alone.
    public sealed class ReleaseButtonClaimModel {
        public bool IsClaimed { get; private set; }

        public void SetClaimed(bool isClaimed) =>
            IsClaimed = isClaimed;
    }
}
