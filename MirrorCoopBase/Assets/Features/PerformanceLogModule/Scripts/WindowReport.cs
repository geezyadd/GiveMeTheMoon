using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.PerformanceLogModule {
    // The size and the mode of the game's window, whether it is the one in front, and the scenes that come and go.
    public sealed class WindowReport {
        private readonly PerformanceLog _log;
        private Vector2Int _size;
        private FullScreenMode _mode;
        private int _vsync;
        private int _limit;

        public WindowReport(PerformanceLog log) =>
            _log = log;

        public void Begin() {
            Resolution display = Screen.currentResolution;
            _log.Write("display", $"size={display.width}x{display.height} hz={display.refreshRateRatio.value:0} displays={Display.displays.Length}");
            Application.focusChanged += OnFocusChanged;
            Application.lowMemory += OnLowMemory;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        public void End() {
            Application.focusChanged -= OnFocusChanged;
            Application.lowMemory -= OnLowMemory;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        public void Tick() {
            if (_size.x == Screen.width && _size.y == Screen.height && _mode == Screen.fullScreenMode
                && _vsync == QualitySettings.vSyncCount && _limit == Application.targetFrameRate)
                return;

            _size = new Vector2Int(Screen.width, Screen.height);
            _mode = Screen.fullScreenMode;
            _vsync = QualitySettings.vSyncCount;
            _limit = Application.targetFrameRate;
            _log.Write("window", $"size={_size.x}x{_size.y} mode={_mode} vsync={_vsync} fps_limit={_limit}");
        }

        private void OnFocusChanged(bool isInFront) =>
            _log.Write("focus", $"in_front={isInFront}");

        private void OnLowMemory() =>
            _log.Write("low_memory", $"ram_mb={SystemInfo.systemMemorySize}");

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) =>
            _log.Write("scene_loaded", $"name={scene.name}");

        private void OnSceneUnloaded(Scene scene) =>
            _log.Write("scene_unloaded", $"name={scene.name}");
    }
}
