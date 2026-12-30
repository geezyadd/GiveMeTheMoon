#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Collections.Generic;
using System.Runtime.InteropServices;
#endif

namespace Features.PerformanceLogModule {
    // Every video card of the computer: a laptop has two, and the game may be running on the weak one. Windows only.
    public static class VideoCardNames {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayDevice {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
            public int State;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
        }

        public static string All() {
            var names = new List<string>();
            var device = new DisplayDevice { Size = Marshal.SizeOf<DisplayDevice>() };
            // A card is there once for each of its outputs.
            for (uint i = 0; EnumDisplayDevices(null, i, ref device, 0); i++)
                if (names.Contains(device.Description) == false)
                    names.Add(device.Description);

            return string.Join(" + ", names);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumDisplayDevices(string device, uint index, ref DisplayDevice found, uint flags);
#else
        public static string All() =>
            "unknown";
#endif
    }
}
