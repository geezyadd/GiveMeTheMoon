namespace Features.PoiFakeCardsModule.Core {
    // Who is locked in at the riddle's telescope (by the network id of their player object): whoever sits down while a
    // set runs, until the riddle is solved or stopped, they are gone from the seat (left the session, died, thrown off)
    // or they give up. A plain leave of the locked player is refused; giving up lets them go and the caller makes a new
    // set. Once open, the next sitter is locked in again.
    public sealed class PoiFakeCardsLock {
        public const uint NOBODY = 0;

        public uint LockedPlayer { get; private set; }

        public bool IsLocked =>
            LockedPlayer != NOBODY;

        // Told every server step who sits at the telescope (NOBODY: no one, or no one alive) and which set runs (0: none).
        public PoiFakeCardsLockChange Step(uint observer, int runningSet) {
            if (IsLocked)
                return IsStillLocked(observer, runningSet) ? PoiFakeCardsLockChange.None : Open();

            if (observer == NOBODY || runningSet <= 0)
                return PoiFakeCardsLockChange.None;

            LockedPlayer = observer;
            return PoiFakeCardsLockChange.Closed;
        }

        public bool CanLeave(uint player) =>
            IsLocked == false || player != LockedPlayer;

        // True: the locked player is let go (the dome opens, the set changes); anyone else's request is refused.
        public bool TryGiveUp(uint player) {
            if (IsLocked == false || player != LockedPlayer)
                return false;

            LockedPlayer = NOBODY;
            return true;
        }

        private bool IsStillLocked(uint observer, int runningSet) =>
            observer == LockedPlayer && runningSet > 0;

        private PoiFakeCardsLockChange Open() {
            LockedPlayer = NOBODY;
            return PoiFakeCardsLockChange.Opened;
        }
    }
}
