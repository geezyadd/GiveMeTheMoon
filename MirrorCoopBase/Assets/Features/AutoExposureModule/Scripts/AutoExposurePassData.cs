using UnityEngine;
using UnityEngine.Rendering.RenderGraphModule;

namespace Features.AutoExposureModule {
    // What one step of the auto exposure needs when the render graph runs it.
    public sealed class AutoExposurePassData {
        public TextureHandle Source;
        public TextureHandle Previous;
        public Material Material;
        public int ShaderPass;
    }
}
