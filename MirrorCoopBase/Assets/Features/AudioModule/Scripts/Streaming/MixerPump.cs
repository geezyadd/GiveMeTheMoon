using System;
using System.Runtime.InteropServices;
using FMOD;
using FMODUnity;
using Debug = UnityEngine.Debug;

namespace Features.AudioModule {
    // Calls back on FMOD's mixer thread for every block it mixes, with the block's length in samples per channel: a
    // steady clock, the same one the sounds play by. It plays only silence. Its owner must dispose it.
    public sealed class MixerPump : IDisposable {
        private const int HIGHEST_PRIORITY = 0;

        // Kept in a field: FMOD holds only the native pointer, which does not keep the delegate alive.
        private static readonly DSP_READ_CALLBACK ReadCallback = OnRead;

        private readonly Action<int> _onMix;

        private GCHandle _handle;
        private DSP _dsp;
        private Channel _channel;
        private float[] _silence = Array.Empty<float>();

        internal MixerPump(Action<int> onMix) {
            _onMix = onMix;
            _handle = GCHandle.Alloc(this);
            DSP_DESCRIPTION description = new() {
                numinputbuffers = 0,
                numoutputbuffers = 1,
                read = ReadCallback,
                userdata = GCHandle.ToIntPtr(_handle),
            };

            RESULT result = RuntimeManager.CoreSystem.createDSP(ref description, out _dsp);
            if (result == RESULT.OK)
                result = RuntimeManager.CoreSystem.playDSP(_dsp, default, false, out _channel);

            if (result != RESULT.OK) {
                Debug.LogError($"Audio: the mixer pump did not start ({result}).");
                return;
            }

            // When too many sounds play FMOD stops mixing the least important ones; the pump must not be one of them.
            _channel.setPriority(HIGHEST_PRIORITY);
        }

        public void Dispose() {
            if (_channel.hasHandle()) {
                _channel.stop();
                _channel.clearHandle();
            }

            if (_dsp.hasHandle()) {
                _dsp.release();
                _dsp.clearHandle();
            }

            if (_handle.IsAllocated)
                _handle.Free();
        }

        [AOT.MonoPInvokeCallback(typeof(DSP_READ_CALLBACK))]
        private static RESULT OnRead(ref DSP_STATE state, IntPtr input, IntPtr output, uint length, int inputChannels, ref int outputChannels) {
            if (state.functions.getuserdata(ref state, out IntPtr userData) != RESULT.OK || userData == IntPtr.Zero)
                return RESULT.OK;

            MixerPump pump = (MixerPump)GCHandle.FromIntPtr(userData).Target;
            pump.WriteSilence(output, (int)length * outputChannels);
            pump._onMix((int)length);
            return RESULT.OK;
        }

        private void WriteSilence(IntPtr output, int count) {
            if (_silence.Length < count)
                _silence = new float[count];

            Marshal.Copy(_silence, 0, output, count);
        }
    }
}
