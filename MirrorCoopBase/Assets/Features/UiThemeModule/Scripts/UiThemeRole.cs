namespace Features.UiThemeModule {
    // What a themed element is; the theme gives each role its colour (and a text its font).
    public enum UiThemeRole {
        Overlay = 0,
        Panel = 1,
        PanelFrame = 2,
        Accent = 3,
        AccentSoft = 4,
        Text = 5,
        TextDim = 6,
        TextAccent = 7,
        Title = 8,
        Button = 9,
        Field = 10,
        Danger = 11,
        // A tab button: like Button, but the open (non-interactable) tab stays lit.
        Tab = 12
    }
}
