namespace Features.MenuModule.Scripts.RunSlots {
    public readonly struct RunSlotRow {
        public readonly string Title;
        public readonly string Details;
        public readonly bool IsTaken;

        public RunSlotRow(string title, string details, bool isTaken) {
            Title = title;
            Details = details;
            IsTaken = isTaken;
        }
    }
}
