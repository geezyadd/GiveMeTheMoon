namespace Features.ContractModule.Scripts.UI.Tasks {
    // How a task line looks: a standing goal in a neutral colour, a ready-to-go line in the accent, or something
    // broken that needs a hand right now (red and pulsing).
    public enum CrewTaskKind {
        Normal = 0,
        Ready = 1,
        Urgent = 2
    }
}
