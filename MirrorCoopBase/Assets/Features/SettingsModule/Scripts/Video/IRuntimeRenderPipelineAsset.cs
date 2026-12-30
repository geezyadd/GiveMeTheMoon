using UnityEngine.Rendering.Universal;

namespace Features.SettingsModule.Video {
    // The session's own copy of the project's URP asset, the one the settings may change.
    public interface IRuntimeRenderPipelineAsset {
        // Null: the project does not draw with URP.
        UniversalRenderPipelineAsset Asset { get; }
    }
}
