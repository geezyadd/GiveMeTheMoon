using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Debug = UnityEngine.Debug;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Features.AudioModule {
    // An FMOD event whose programmer instrument plays live samples from an IPcmSource, so the event's effects,
    // parameters and spatializer work on them. Each instance needs a source of its own. Its owner must dispose it.
    // Made for an empty event reference it does nothing.
    public sealed class PcmSoundInstance : IDisposable {
        private const int CHANNELS = 1;
        // How many samples FMOD asks for at once. Smaller is less delay and more risk of gaps.
        private const int DECODE_BUFFER_SAMPLES = 1024;
        // FMOD needs a length; nothing of it is allocated, the samples come from the source as they play.
        private const int LENGTH_SECONDS = 3600;
        private const int NO_SUBSOUND = -1;

        // Kept in fields: FMOD holds only the native pointers, which does not keep the delegates alive.
        private static readonly EVENT_CALLBACK EventCallback = OnEvent;
        private static readonly SOUND_PCMREAD_CALLBACK ReadCallback = OnRead;

        private readonly IPcmSource _source;
        private readonly object _readLock = new();
        private readonly HashSet<string> _missingParameters = new();
        private readonly EventPitchShift _pitchShift = new();

        private EventInstance _instance;
        private float[] _samples = new float[DECODE_BUFFER_SAMPLES];

        internal PcmSoundInstance(EventReference sound, IPcmSource source) {
            _source = source;
            if (sound.IsNull)
                return;

            _instance = RuntimeManager.CreateInstance(sound);
            // FMOD's threads find this object through the handle; it is freed once FMOD has destroyed the event.
            _instance.setUserData(GCHandle.ToIntPtr(GCHandle.Alloc(this)));
            _instance.setCallback(
                EventCallback,
                EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND
                | EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND
                | EVENT_CALLBACK_TYPE.DESTROYED);
        }

        // False for an empty event reference: there is nothing to start.
        public bool HasEvent =>
            _instance.isValid();

        public bool IsPlaying {
            get {
                if (_instance.isValid() == false)
                    return false;

                _instance.getPlaybackState(out PLAYBACK_STATE state);
                return state != PLAYBACK_STATE.STOPPED;
            }
        }

        public void Start() {
            if (_instance.isValid())
                _instance.start();
        }

        // For an event with a spatializer: set it before the start too, or it starts at the world origin.
        public void SetPosition(Vector3 position) {
            if (_instance.isValid())
                _instance.set3DAttributes(position.To3DAttributes());
        }

        // The event's own (not global) FMOD parameter. An event without it is reported once and plays on unchanged.
        public void SetParameter(string parameterName, float value) {
            if (_instance.isValid() == false)
                return;

            RESULT result = _instance.setParameterByName(parameterName, value);
            if (result != RESULT.OK && _missingParameters.Add(parameterName))
                Debug.LogWarning($"Audio: '{ReadPath()}' does not take the parameter '{parameterName}' ({result}).");
        }

        // Multiplies the volume the event has in FMOD Studio: 1 is unchanged, 0 is silence.
        public void SetVolume(float volume) {
            if (_instance.isValid())
                _instance.setVolume(volume);
        }

        // 1 is unchanged, 2 an octave higher; the speed stays. Set it every frame while the event plays: it takes hold only
        // once the event has started.
        public void SetVoicePitch(float pitch) {
            if (_instance.isValid())
                _pitchShift.Set(_instance, pitch);
        }

        // Stops it with its fade and releases the instance; it reads its source until the fade is over.
        public void Dispose() {
            if (_instance.isValid() == false)
                return;

            _pitchShift.Remove();
            _instance.stop(STOP_MODE.ALLOWFADEOUT);
            _instance.release();
            _instance.clearHandle();
        }

        private string ReadPath() {
            _instance.getDescription(out EventDescription description);
            description.getPath(out string path);
            return path;
        }

        [AOT.MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
        private static RESULT OnEvent(EVENT_CALLBACK_TYPE type, IntPtr eventPointer, IntPtr parameters) {
            EventInstance instance = new(eventPointer);
            if (instance.getUserData(out IntPtr userData) != RESULT.OK || userData == IntPtr.Zero)
                return RESULT.OK;

            switch (type) {
                case EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND:
                    return GiveSound(userData, parameters);
                case EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND:
                    return ReleaseSound(parameters);
                case EVENT_CALLBACK_TYPE.DESTROYED:
                    GCHandle.FromIntPtr(userData).Free();
                    return RESULT.OK;
                default:
                    return RESULT.OK;
            }
        }

        private static RESULT GiveSound(IntPtr userData, IntPtr parameters) {
            PcmSoundInstance target = (PcmSoundInstance)GCHandle.FromIntPtr(userData).Target;
            RESULT result = target.CreateSound(userData, out Sound sound);
            if (result != RESULT.OK)
                return result;

            PROGRAMMER_SOUND_PROPERTIES properties = Marshal.PtrToStructure<PROGRAMMER_SOUND_PROPERTIES>(parameters);
            properties.sound = sound.handle;
            properties.subsoundIndex = NO_SUBSOUND;
            Marshal.StructureToPtr(properties, parameters, false);
            return RESULT.OK;
        }

        private static RESULT ReleaseSound(IntPtr parameters) {
            PROGRAMMER_SOUND_PROPERTIES properties = Marshal.PtrToStructure<PROGRAMMER_SOUND_PROPERTIES>(parameters);
            Sound sound = new(properties.sound);
            return sound.hasHandle() ? sound.release() : RESULT.OK;
        }

        private RESULT CreateSound(IntPtr userData, out Sound sound) {
            int sampleRate = _source.SampleRate;
            CREATESOUNDEXINFO info = new() {
                cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>(),
                numchannels = CHANNELS,
                defaultfrequency = sampleRate,
                format = SOUND_FORMAT.PCMFLOAT,
                decodebuffersize = DECODE_BUFFER_SAMPLES,
                length = (uint)(sampleRate * CHANNELS * sizeof(float)) * LENGTH_SECONDS,
                pcmreadcallback = ReadCallback,
                userdata = userData,
            };

            return RuntimeManager.CoreSystem.createSound(
                string.Empty,
                MODE.OPENUSER | MODE.CREATESTREAM | MODE.LOOP_NORMAL,
                ref info,
                out sound);
        }

        [AOT.MonoPInvokeCallback(typeof(SOUND_PCMREAD_CALLBACK))]
        private static RESULT OnRead(IntPtr soundPointer, IntPtr data, uint byteCount) {
            Sound sound = new(soundPointer);
            if (sound.getUserData(out IntPtr userData) != RESULT.OK || userData == IntPtr.Zero)
                return RESULT.OK;

            PcmSoundInstance target = (PcmSoundInstance)GCHandle.FromIntPtr(userData).Target;
            target.FillFromSource(data, (int)(byteCount / sizeof(float)));
            return RESULT.OK;
        }

        // FMOD fills a new sound on the thread that creates it and reads it on its stream thread afterwards.
        private void FillFromSource(IntPtr data, int count) {
            lock (_readLock) {
                if (_samples.Length < count)
                    _samples = new float[count];

                _source.Read(_samples, count);
                Marshal.Copy(_samples, 0, data, count);
            }
        }
    }
}
