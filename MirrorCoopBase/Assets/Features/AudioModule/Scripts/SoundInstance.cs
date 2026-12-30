using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Features.AudioModule {
    // A long sound (music, ambience, a loop) its owner starts and stops. It holds one FMOD event instance and must be
    // disposed when no longer needed: Dispose stops it and releases the instance. Made for an empty event reference
    // it does nothing.
    public sealed class SoundInstance : IDisposable {
        private const string INTENSITY_PARAMETER = "Intensity";

        private EventInstance _instance;
        private bool _isDisposed;
        private bool _isIntensityFailureLogged;

        internal SoundInstance(EventReference sound) {
            if (sound.IsNull == false)
                _instance = RuntimeManager.CreateInstance(sound);
        }

        public bool IsPlaying {
            get {
                if (_instance.isValid() == false)
                    return false;

                _instance.getPlaybackState(out PLAYBACK_STATE state);
                return state != PLAYBACK_STATE.STOPPED;
            }
        }

        // Starts it from the beginning, also after a stop.
        public void Start() {
            if (_isDisposed == false && _instance.isValid())
                _instance.start();
        }

        // Where a 3D event sounds from; call it before Start and whenever its source moves. A 2D event ignores it.
        public void SetPosition(Vector3 position) {
            if (_isDisposed == false && _instance.isValid())
                _instance.set3DAttributes(position.To3DAttributes());
        }

        // How loud it is, 0 silent to 1 as the event is mixed; on top of what the event and its bus do.
        public void SetVolume(float volume) {
            if (_isDisposed == false && _instance.isValid())
                _instance.setVolume(Mathf.Clamp01(volume));
        }

        // How high it sounds: 1 as made, 2 an octave higher; it also plays that much faster.
        public void SetPitch(float pitch) {
            if (_isDisposed == false && _instance.isValid())
                _instance.setPitch(pitch);
        }

        // fadeOut: lets the event's own fade (AHDSR release) play out; false cuts it at once.
        public void Stop(bool fadeOut = true) {
            if (_instance.isValid())
                _instance.stop(fadeOut ? STOP_MODE.ALLOWFADEOUT : STOP_MODE.IMMEDIATE);
        }

        // The event's own (not global) FMOD parameter "Intensity", 0 to 1. What it does is drawn in FMOD Studio; for the
        // music it is how much of it is heard, for a snapshot how strong it is (a snapshot's volume does not change it).
        // An event without the parameter is reported once and plays on unchanged.
        public void SetIntensity(float intensity) {
            if (_instance.isValid() == false)
                return;

            FMOD.RESULT result = _instance.setParameterByName(INTENSITY_PARAMETER, Mathf.Clamp01(intensity));
            if (result == FMOD.RESULT.OK || _isIntensityFailureLogged)
                return;

            _isIntensityFailureLogged = true;
            Debug.LogWarning($"Audio: '{ReadPath()}' does not take the parameter '{INTENSITY_PARAMETER}' ({result}).");
        }

        // Stops it with its fade and releases the instance; FMOD frees it once the fade is over.
        public void Dispose() {
            if (_isDisposed)
                return;

            _isDisposed = true;
            if (_instance.isValid() == false)
                return;

            _instance.stop(STOP_MODE.ALLOWFADEOUT);
            _instance.release();
            _instance.clearHandle();
        }

        private string ReadPath() {
            _instance.getDescription(out EventDescription description);
            description.getPath(out string path);
            return path;
        }
    }
}
