using FMOD;
using FMOD.Studio;
using UnityEngine;

namespace Features.AudioModule {
    // Shifts the pitch of a playing FMOD event without changing its speed: a live source cannot be played faster than it
    // comes in, so the event's own pitch is of no use for it. Pitch 1 takes the shift off, so it costs nothing.
    internal sealed class EventPitchShift {
        private const float UNCHANGED = 1f;

        private DSP _shift;
        private ChannelGroup _group;
        private float _pitch = UNCHANGED;

        // Call it every frame: the event has its channel group only some time after its start, and a new one after a
        // restart.
        public void Set(EventInstance instance, float pitch) {
            if (Mathf.Approximately(pitch, UNCHANGED)) {
                Remove();
                return;
            }

            if (instance.getChannelGroup(out ChannelGroup group) != RESULT.OK)
                return;

            if (_shift.hasHandle() == false || group.handle != _group.handle)
                Add(group);

            if (_shift.hasHandle() == false || Mathf.Approximately(pitch, _pitch))
                return;

            _pitch = pitch;
            _shift.setParameterFloat((int)DSP_PITCHSHIFT.PITCH, pitch);
        }

        // Before the event is released. The group may be gone already: then there is nothing to take the shift off.
        public void Remove() {
            if (_shift.hasHandle() == false)
                return;

            _group.removeDSP(_shift);
            _shift.release();
            _shift.clearHandle();
            _group.clearHandle();
            _pitch = UNCHANGED;
        }

        private void Add(ChannelGroup group) {
            Remove();
            if (FMODUnity.RuntimeManager.CoreSystem.createDSPByType(DSP_TYPE.PITCHSHIFT, out DSP shift) != RESULT.OK)
                return;

            // Before the event's panner: after it the sound has more channels than the shifter takes by default, and it
            // would let them through unchanged.
            if (group.addDSP(CHANNELCONTROL_DSP_INDEX.TAIL, shift) != RESULT.OK) {
                shift.release();
                return;
            }

            _shift = shift;
            _group = group;
        }
    }
}
