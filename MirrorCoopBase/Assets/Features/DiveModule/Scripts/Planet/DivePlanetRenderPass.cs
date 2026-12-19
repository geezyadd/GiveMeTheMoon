using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Features.DiveModule.Planet {
    // Draws the far planet once more over itself with the fog switched off for it alone: the dive scene's fog hides
    // everything past a few hundred metres. The planet is picked by a rendering layer of its own; the depth it already
    // wrote keeps nearer things in front of it.
    public sealed class DivePlanetRenderPass : ScriptableRenderPass {
        private const string PASS_NAME = "Dive Planet";

        private static readonly List<ShaderTagId> _shaderTagIds = new() {
            new ShaderTagId("UniversalForward"),
            new ShaderTagId("UniversalForwardOnly"),
        };

        private sealed class PassData {
            public RendererListHandle Planet;
            public GlobalKeyword FogKeyword;
        }

        private readonly uint _renderingLayer;

        public DivePlanetRenderPass(uint renderingLayer) {
            _renderingLayer = renderingLayer;
            renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            DrawingSettings drawing = RenderingUtils.CreateDrawingSettings(_shaderTagIds, renderingData, cameraData,
                frameData.Get<UniversalLightData>(), SortingCriteria.CommonOpaque);
            FilteringSettings filtering = new(RenderQueueRange.opaque, cameraData.camera.cullingMask, _renderingLayer);
            using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass(PASS_NAME, out PassData passData)) {
                passData.Planet = renderGraph.CreateRendererList(new RendererListParams(renderingData.cullResults, drawing, filtering));
                passData.FogKeyword = GlobalKeyword.Create(FogKeywordName(RenderSettings.fogMode));
                builder.UseRendererList(passData.Planet);
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0);
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc<PassData>(ExecutePass);
            }
        }

        private static string FogKeywordName(FogMode mode) =>
            mode == FogMode.Linear ? "FOG_LINEAR" : mode == FogMode.Exponential ? "FOG_EXP" : "FOG_EXP2";

        private static void ExecutePass(PassData passData, RasterGraphContext context) {
            context.cmd.DisableKeyword(passData.FogKeyword);
            context.cmd.DrawRendererList(passData.Planet);
            context.cmd.EnableKeyword(passData.FogKeyword);
        }
    }
}
