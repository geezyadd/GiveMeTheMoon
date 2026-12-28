namespace Features.RunSaveModule.Data {
    // Which slot the host's session plays in, chosen in the menu. No slot: nothing is saved (a client, a debug host).
    public sealed class RunSaveSession {
        private const int NO_SLOT = -1;

        public int Slot { get; private set; } = NO_SLOT;
        // Nothing to go on from: what the slot holds is gone with the first save.
        public bool IsNew { get; private set; }

        public bool IsOn => Slot != NO_SLOT;

        public void StartNew(int slot) {
            Slot = slot;
            IsNew = true;
        }

        public void Continue(int slot) {
            Slot = slot;
            IsNew = false;
        }

        // Another run of this session goes on from what was just written.
        public void MarkSaved() =>
            IsNew = false;

        public void Stop() {
            Slot = NO_SLOT;
            IsNew = false;
        }
    }
}
