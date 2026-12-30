using UnityEngine.Rendering.Universal;

namespace Features.AutoExposureModule {
    public interface IAutoExposureRenderer {
        // Exposes the picture of the camera this renderer renders now; asked again every frame.
        public void Enqueue(ScriptableRenderer renderer);

        // The next frame takes its exposure at once instead of getting used to it.
        public void Restart();
    }
}
