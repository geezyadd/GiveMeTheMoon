namespace Features.HandHoldModule {
    public readonly struct HandHoldWishState {
        public readonly bool IsButtonHeld;
        public readonly bool IsHoldingItem;
        public readonly bool IsSeated;
        public readonly bool IsControlBlocked;
        public readonly bool IsCursorFree;

        public HandHoldWishState(bool isButtonHeld, bool isHoldingItem, bool isSeated, bool isControlBlocked,
            bool isCursorFree) {
            IsButtonHeld = isButtonHeld;
            IsHoldingItem = isHoldingItem;
            IsSeated = isSeated;
            IsControlBlocked = isControlBlocked;
            IsCursorFree = isCursorFree;
        }
    }
}
