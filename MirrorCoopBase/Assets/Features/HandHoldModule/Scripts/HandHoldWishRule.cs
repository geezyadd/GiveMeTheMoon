namespace Features.HandHoldModule {
    // Whether the owner's held hand-hold button counts as wanting to grip: the same gating as the slap's press (an item
    // in the hand, a seat, a control block or a free cursor take the button away).
    public sealed class HandHoldWishRule {
        public bool Allows(in HandHoldWishState state) =>
            state.IsButtonHeld
            && state.IsHoldingItem == false
            && state.IsSeated == false
            && state.IsControlBlocked == false
            && state.IsCursorFree == false;
    }
}
