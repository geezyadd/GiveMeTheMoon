using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace Features.AutoExposureModule {
    // Three steps before the post-processing (AutoExposure.shader): the picture's brightness into a small texture, the
    // exposure in stops moved toward what that brightness asks for (one pixel kept from frame to frame), and the picture
    // multiplied by it. Nothing is read back from the graphics card.
    public sealed class AutoExposureRenderPass : ScriptableRenderPass, IAutoExposureRenderer, IInitializable, IDisposable {
        private const string PASS_NAME = "Auto Exposure";
        private const string BRIGHTNESS_TEXTURE_NAME = "_AutoExposureBrightness";
        // The same numbers as in AutoExposure.shader.
        private const int BRIGHTNESS_WIDTH = 32;
        private const int BRIGHTNESS_HEIGHT = 18;
        private const int MEASURE_PASS = 0;
        private const int ADAPT_PASS = 1;
        private const int EXPOSE_PASS = 2;
        // After a hitch the view must not jump.
        private const float LONGEST_FRAME_SECONDS = 0.1f;

        private static readonly int _previousId = Shader.PropertyToID("_AutoExposurePrevious");
        private static readonly int _shapeId = Shader.PropertyToID("_AutoExposureShape");
        private static readonly int _limitsId = Shader.PropertyToID("_AutoExposureLimits");
        private static readonly Vector4 _fullScaleBias = new(1f, 1f, 0f, 0f);

        private readonly AutoExposureConfiguration _configuration;
        private readonly RTHandle[] _exposures = new RTHandle[2];

        private Material _material;
        private int _currentIndex;
        private bool _isRestarted = true;

        public AutoExposureRenderPass(AutoExposureConfiguration configuration) {
            _configuration = configuration;
        }

        public void Initialize() {
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            profilingSampler = new ProfilingSampler(PASS_NAME);
            // The pass reads the camera colour it writes: URP must not render straight into the back buffer.
            requiresIntermediateTexture = true;
            _material = CoreUtils.CreateEngineMaterial(_configuration.Shader);
            for (int i = 0; i < _exposures.Length; i++)
                _exposures[i] = RTHandles.Alloc(1, 1, GraphicsFormat.R16_SFloat, name: "_AutoExposure" + i);
        }

        public void Dispose() {
            CoreUtils.Destroy(_material);
            foreach (RTHandle exposure in _exposures)
                exposure?.Release();
        }

        public void Restart() =>
            _isRestarted = true;

        public void Enqueue(ScriptableRenderer renderer) {
            float seconds = Mathf.Min(Time.unscaledDeltaTime, LONGEST_FRAME_SECONDS);
            float darkenShare = _isRestarted ? 1f : 1f - Mathf.Exp(-_configuration.DarkenSpeed * seconds);
            float lightenShare = _isRestarted ? 1f : 1f - Mathf.Exp(-_configuration.LightenSpeed * seconds);
            _isRestarted = false;
            _material.SetVector(_shapeId, new Vector4(_configuration.UsualStops, _configuration.Strength, _configuration.CountedRange, 0f));
            _material.SetVector(_limitsId, new Vector4(-_configuration.MostDarkened, _configuration.MostLightened, darkenShare, lightenShare));
            renderer.EnqueuePass(this);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            if (resourceData.isActiveTargetBackBuffer)
                return;

            TextureHandle picture = resourceData.activeColorTexture;
            TextureHandle previous = renderGraph.ImportTexture(_exposures[_currentIndex]);
            _currentIndex = 1 - _currentIndex;
            TextureHandle exposure = renderGraph.ImportTexture(_exposures[_currentIndex]);
            TextureHandle brightness = renderGraph.CreateTexture(new TextureDesc(BRIGHTNESS_WIDTH, BRIGHTNESS_HEIGHT) {
                name = BRIGHTNESS_TEXTURE_NAME,
                colorFormat = GraphicsFormat.R16_SFloat,
            });

            AddStep(renderGraph, MEASURE_PASS, picture, TextureHandle.nullHandle, brightness, AccessFlags.WriteAll);
            AddStep(renderGraph, ADAPT_PASS, brightness, previous, exposure, AccessFlags.WriteAll);
            AddStep(renderGraph, EXPOSE_PASS, exposure, TextureHandle.nullHandle, picture, AccessFlags.ReadWrite);
        }

        private void AddStep(RenderGraph renderGraph, int shaderPass, TextureHandle source, TextureHandle previous, TextureHandle target, AccessFlags targetAccess) {
            using IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass(PASS_NAME, out AutoExposurePassData passData, profilingSampler);
            passData.Source = source;
            passData.Previous = previous;
            passData.Material = _material;
            passData.ShaderPass = shaderPass;
            builder.UseTexture(source);
            if (previous.IsValid())
                builder.UseTexture(previous);

            builder.SetRenderAttachment(target, 0, targetAccess);
            builder.SetRenderFunc<AutoExposurePassData>(ExecutePass);
        }

        private static void ExecutePass(AutoExposurePassData passData, RasterGraphContext context) {
            if (passData.Previous.IsValid())
                passData.Material.SetTexture(_previousId, passData.Previous);

            Blitter.BlitTexture(context.cmd, passData.Source, _fullScaleBias, passData.Material, passData.ShaderPass);
        }
    }
}
