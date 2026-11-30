using Features.CameraModule.Scripts.Services;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.MvpModule;
using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.UI {
    // The chart ConstellationChartModel asks for, laid over the screen at the sky's scale: its stars cover the sky's when
    // the player looks at the constellation's middle. Built one texel per screen pixel (the camera's view angle and the
    // screen's height), so it stays sharp, and built again when those change. A chart fades in and out; another
    // constellation's chart waits for the old one to fade out.
    public sealed class ConstellationChartPresenter : PresenterBehaviour<ConstellationChartViewBase> {
        // A chart is built again when the screen's pixels per view tangent move further than this share from its own.
        private const float REBUILD_SHARE = 0.05f;
        private const float MIN_VIEW_TANGENT = 0.01f;

        private readonly ConstellationChartModel _constellationChartModel;
        private readonly IConstellationChartBuilder _constellationChartBuilder;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly IGameCameraService _gameCameraService;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;

        private ConstellationChart _chart;
        private string _chartConstellation;
        private float _chartPixelsPerTangent;

        public ConstellationChartPresenter(ConstellationChartModel constellationChartModel, IConstellationChartBuilder constellationChartBuilder,
                                           ConstellationCatalog constellationCatalog, IGameCameraService gameCameraService,
                                           ConstellationSearchConfiguration constellationSearchConfiguration) {
            _constellationChartModel = constellationChartModel;
            _constellationChartBuilder = constellationChartBuilder;
            _constellationCatalog = constellationCatalog;
            _gameCameraService = gameCameraService;
            _constellationSearchConfiguration = constellationSearchConfiguration;
        }

        protected override void OnViewSet() {
            _constellationChartModel.OnChanged += OnChartChanged;
            _gameCameraService.LookApplied += OnLookApplied;
            View.OnFadedOut += DestroyChart;
            OnChartChanged();
        }

        protected override void OnDisposed() {
            _constellationChartModel.OnChanged -= OnChartChanged;
            _gameCameraService.LookApplied -= OnLookApplied;
            View.OnFadedOut -= DestroyChart;
            DestroyChart();
        }

        private void OnChartChanged() {
            if (_chartConstellation != null && _chartConstellation != _constellationChartModel.ConstellationId)
                View.FadeOutChart(_constellationSearchConfiguration.ChartFadeSeconds);

            OnLookApplied();
        }

        // Every frame after the camera's look: a wanted chart is built here once the old one is gone and there is a camera.
        private void OnLookApplied() {
            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null)
                return;

            string wanted = _constellationChartModel.ConstellationId;
            if (wanted != null && NeedsBuild(wanted, PixelsPerTangent(camera)))
                Build(wanted, PixelsPerTangent(camera));
            if (_chart.Lines != null)
                View.FitChart(HalfViewTangent(camera));
        }

        private bool NeedsBuild(string constellationId, float pixelsPerTangent) =>
            _chartConstellation == null
            || _chartConstellation == constellationId && Mathf.Abs(pixelsPerTangent - _chartPixelsPerTangent) > _chartPixelsPerTangent * REBUILD_SHARE;

        private void Build(string constellationId, float pixelsPerTangent) {
            DestroyChart();
            _chartConstellation = constellationId;
            _chartPixelsPerTangent = pixelsPerTangent;
            if (_constellationChartBuilder.TryBuild(constellationId, pixelsPerTangent, out _chart))
                View.ShowChart(_chart, FindDisplayName(constellationId), _constellationSearchConfiguration.ChartFadeSeconds);
        }

        private string FindDisplayName(string constellationId) =>
            _constellationCatalog.TryFindIndex(constellationId, out int index) ? _constellationCatalog.Constellations[index].DisplayName : string.Empty;

        private void DestroyChart() {
            if (_chart.Lines != null)
                Object.Destroy(_chart.Lines);
            if (_chart.Stars != null)
                Object.Destroy(_chart.Stars);

            _chart = default;
            _chartConstellation = null;
        }

        private static float PixelsPerTangent(Camera camera) =>
            camera.pixelHeight * 0.5f / HalfViewTangent(camera);

        private static float HalfViewTangent(Camera camera) =>
            Mathf.Max(Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad), MIN_VIEW_TANGENT);
    }
}
