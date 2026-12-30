using System;
using System.IO;
using UnityEngine;

namespace Features.PerformanceLogModule {
    // The first lines of the log: which build it is and what computer it runs on. No names of the computer or its user.
    public sealed class ComputerReport {
        private readonly PerformanceLog _log;

        public ComputerReport(PerformanceLog log) =>
            _log = log;

        // The battery's level is -1 with none.
        public static string Battery =>
            SystemInfo.batteryLevel < 0f ? "none" : $"{SystemInfo.batteryStatus}_{Mathf.RoundToInt(SystemInfo.batteryLevel * 100f)}%";

        public void Write() {
            // The folder of a build is named after it.
            string folder = Path.GetFileName(Path.GetDirectoryName(Application.dataPath));
            _log.Write("launch", $"date={DateTime.Now:yyyy-MM-dd} build=\"{folder}\" version={Application.version} guid={Application.buildGUID} editor={Application.isEditor} development={Debug.isDebugBuild}");
            _log.Write("processor", $"name=\"{SystemInfo.processorType.Trim()}\" threads={SystemInfo.processorCount} mhz={SystemInfo.processorFrequency} ram_mb={SystemInfo.systemMemorySize}");
            _log.Write("video_card", $"name=\"{SystemInfo.graphicsDeviceName}\" memory_mb={SystemInfo.graphicsMemorySize} api=\"{SystemInfo.graphicsDeviceVersion}\" shader_level={SystemInfo.graphicsShaderLevel} all=\"{VideoCardNames.All()}\"");
            _log.Write("system", $"os=\"{SystemInfo.operatingSystem}\" device={SystemInfo.deviceType} battery={Battery} frame_times={FrameTimingManager.IsFeatureEnabled()}");
        }
    }
}
