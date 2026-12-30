using System;
using Features.DiveModule;
using Features.DiveModule.FarRocks;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Features.PerformanceLogModule {
    // Reads the numbers of the frame that has just ended. The threads' and the video card's times come a few frames late.
    public sealed class FrameNumbersReader {
        private const float COMPUTER_LOOK_SECONDS = 0.25f;
        private const float MILLISECONDS_PER_NANOSECOND = 1e-6f;
        private const float PERCENT = 100f;
        private const float THOUSAND = 1000f;

        private readonly DiveRockRegistry _nearRocks;
        private readonly DiveFarRockModel _farRocks;
        private readonly DiveCrystalDrawer _crystals;
        private readonly DiveRockBreakModel _breaks;
        private readonly ComputerLoad _computer = new();
        private readonly FrameNumbers _numbers = new();
        private readonly FrameTiming[] _timings = new FrameTiming[1];
        private ProfilerRecorder _physics;
        private ProfilerRecorder _shaders;
        private ProfilerRecorder _batches;
        private ProfilerRecorder _passes;
        private ProfilerRecorder _triangles;
        private float _computerLookIn;
        private float _fixedTime;
        private int _collections;
        private int _broken;

        public FrameNumbersReader(DiveRockRegistry nearRocks, DiveFarRockModel farRocks, DiveCrystalDrawer crystals,
            DiveRockBreakModel breaks) {
            _nearRocks = nearRocks;
            _farRocks = farRocks;
            _crystals = crystals;
            _breaks = breaks;
        }

        public void Begin() {
            _physics = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "Physics.Simulate");
            _shaders = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shader.CreateGPUProgram");
            _batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            _passes = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            _triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            _fixedTime = Time.fixedTime;
            _collections = GC.CollectionCount(0);
            _breaks.Broke += OnBroke;
        }

        public void End() {
            _breaks.Broke -= OnBroke;
            _physics.Dispose();
            _shaders.Dispose();
            _batches.Dispose();
            _passes.Dispose();
            _triangles.Dispose();
        }

        // The same object every time.
        public FrameNumbers Read(float seconds) {
            ReadTimes();
            ReadWork();
            ReadScene();
            ReadComputer(seconds);
            return _numbers;
        }

        private void ReadTimes() {
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, _timings) > 0) {
                _numbers[FrameNumber.MainThread] = (float)_timings[0].cpuMainThreadFrameTime;
                _numbers[FrameNumber.RenderThread] = (float)_timings[0].cpuRenderThreadFrameTime;
                _numbers[FrameNumber.VideoCard] = (float)_timings[0].gpuFrameTime;
            }

            _numbers[FrameNumber.Physics] = LastOf(_physics) * MILLISECONDS_PER_NANOSECOND;
            _numbers[FrameNumber.ShaderBuilding] = LastOf(_shaders) * MILLISECONDS_PER_NANOSECOND;
        }

        private void ReadWork() {
            _numbers[FrameNumber.FixedSteps] = Mathf.Round((Time.fixedTime - _fixedTime) / Time.fixedDeltaTime);
            _fixedTime = Time.fixedTime;
            int collections = GC.CollectionCount(0);
            _numbers[FrameNumber.Collections] = collections - _collections;
            _collections = collections;
            _numbers[FrameNumber.BrokenRocks] = _broken;
            _broken = 0;
        }

        private void ReadScene() {
            _numbers[FrameNumber.Batches] = LastOf(_batches);
            _numbers[FrameNumber.ShaderPasses] = LastOf(_passes);
            _numbers[FrameNumber.ThousandTriangles] = LastOf(_triangles) / THOUSAND;
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
            _numbers[FrameNumber.RenderScale] = pipeline != null ? pipeline.renderScale * PERCENT : PERCENT;
            _numbers[FrameNumber.NearRocks] = _nearRocks.Rocks.Count;
            _numbers[FrameNumber.FarRocks] = _farRocks.RockCount;
            _numbers[FrameNumber.Crystals] = _crystals.DrawnCount;
        }

        private void ReadComputer(float seconds) {
            _computerLookIn -= seconds;
            if (_computerLookIn > 0f)
                return;

            _computerLookIn = COMPUTER_LOOK_SECONDS;
            _computer.Measure();
            _numbers[FrameNumber.FixedSum] = _computer.SumMilliseconds;
            _numbers[FrameNumber.GameLoad] = _computer.GamePercent;
            _numbers[FrameNumber.OthersLoad] = _computer.OthersPercent;
        }

        private void OnBroke(DiveRockBreak _) =>
            _broken++;

        // A counter the build does not have gives 0.
        private static float LastOf(ProfilerRecorder recorder) =>
            recorder.Valid ? recorder.LastValue : 0f;
    }
}
