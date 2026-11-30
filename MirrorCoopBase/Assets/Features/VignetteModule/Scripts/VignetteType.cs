namespace Features.VignetteModule {
    // The vignettes the screen can have. A new one is a value at the end here and a preset in VignetteConfiguration.
    public enum VignetteType {
        // The scene's own, from its global volume profile.
        Default = 0,
        // A round hole with black around it: the view through a telescope.
        Telescope = 1,
    }
}
