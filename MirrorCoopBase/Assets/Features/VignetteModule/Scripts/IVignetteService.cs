namespace Features.VignetteModule {
    // The local player's vignette. It changes at once: cover the screen when the change must not be seen.
    public interface IVignetteService {
        public VignetteType Current { get; }

        public void Show(VignetteType type);
    }
}
