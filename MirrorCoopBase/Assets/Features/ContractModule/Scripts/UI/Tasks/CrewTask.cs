namespace Features.ContractModule.Scripts.UI.Tasks {
    // One line of the crew's task bar.
    public readonly struct CrewTask {
        public string Text { get; }
        public CrewTaskKind Kind { get; }

        public CrewTask(string text, CrewTaskKind kind) {
            Text = text;
            Kind = kind;
        }
    }
}
