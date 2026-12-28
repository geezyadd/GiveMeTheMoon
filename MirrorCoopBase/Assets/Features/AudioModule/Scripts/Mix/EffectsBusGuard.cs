using System;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Zenject;
using Debug = UnityEngine.Debug;

namespace Features.AudioModule.Mix {
    // Keeps the bus of the sound effects from drowning the rest: a limiter holds all of them together under a ceiling, and
    // after it they are turned down while a voice is heard. Both stand before the bus' own fader, so the volume setting
    // still counts. (FMOD's compressor with a sidechain from the voices' bus did not hear them, so their level is read here.)
    public sealed class EffectsBusGuard : IInitializable, ITickable, IDisposable {
        private const string EFFECTS_BUS = "bus:/All/Sfx";
        private const string VOICE_BUS = "bus:/All/Voice";

        private readonly AudioMixConfiguration _configuration;
        private readonly VoiceDuck _duck;

        private Bus _effects;
        private Bus _voices;
        private ChannelGroup _effectsGroup;
        private DSP _limiter;
        private DSP _ducker;
        private DSP _voiceMeter;

        public EffectsBusGuard(AudioMixConfiguration configuration) {
            _configuration = configuration;
            _duck = new VoiceDuck(configuration);
        }

        public void Initialize() {
            if (TryLock(EFFECTS_BUS, out _effects, out _effectsGroup) == false)
                return;

            // The tail is where the sound comes in, so the one added last is the first it goes through.
            if (TryLock(VOICE_BUS, out _voices, out ChannelGroup voiceGroup)) {
                AddFirst(DSP_TYPE.FADER, out _ducker);
                voiceGroup.getDSP(CHANNELCONTROL_DSP_INDEX.HEAD, out _voiceMeter);
                _voiceMeter.setMeteringEnabled(false, true);
            }

            AddFirst(DSP_TYPE.LIMITER, out _limiter);
            _limiter.setParameterFloat((int)DSP_LIMITER.CEILING, _configuration.Ceiling);
            _limiter.setParameterFloat((int)DSP_LIMITER.RELEASETIME, _configuration.LimiterRelease);
            _limiter.setParameterBool((int)DSP_LIMITER.MODE, true);
        }

        public void Tick() {
            if (_ducker.hasHandle() == false)
                return;

            _duck.Step(ReadVoiceLevel(), Time.unscaledDeltaTime);
            _ducker.setParameterFloat((int)DSP_FADER.GAIN, _duck.Gain);
        }

        public void Dispose() {
            if (RuntimeManager.IsInitialized == false)
                return;

            Remove(ref _ducker);
            Remove(ref _limiter);
            if (_effects.isValid())
                _effects.unlockChannelGroup();
            if (_voices.isValid())
                _voices.unlockChannelGroup();
        }

        private float ReadVoiceLevel() {
            _voiceMeter.getMeteringInfo(IntPtr.Zero, out DSP_METERING_INFO info);
            float level = 0f;
            for (int i = 0; i < info.numchannels; i++)
                level = Mathf.Max(level, info.rmslevel[i]);
            return level;
        }

        private void AddFirst(DSP_TYPE type, out DSP dsp) {
            if (Check(RuntimeManager.CoreSystem.createDSPByType(type, out dsp), type.ToString()))
                Check(_effectsGroup.addDSP(CHANNELCONTROL_DSP_INDEX.TAIL, dsp), type.ToString());
        }

        private void Remove(ref DSP dsp) {
            if (dsp.hasHandle() == false)
                return;

            _effectsGroup.removeDSP(dsp);
            dsp.release();
            dsp.clearHandle();
        }

        // A bus has a channel group only while something plays on it, unless it is locked.
        private static bool TryLock(string path, out Bus bus, out ChannelGroup group) {
            group = default;
            if (RuntimeManager.StudioSystem.getBus(path, out bus) != RESULT.OK) {
                Debug.LogWarning($"Audio: no FMOD bus '{path}' in the loaded banks, the effects are not held back for it.");
                return false;
            }

            bus.lockChannelGroup();
            RuntimeManager.StudioSystem.flushCommands();
            return Check(bus.getChannelGroup(out group), path);
        }

        private static bool Check(RESULT result, string what) {
            if (result != RESULT.OK)
                Debug.LogWarning($"Audio: the effects bus guard failed at '{what}' ({result}).");

            return result == RESULT.OK;
        }
    }
}
