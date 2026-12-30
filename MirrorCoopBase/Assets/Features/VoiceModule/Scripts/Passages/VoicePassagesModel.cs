using System.Collections.Generic;
using UnityEngine;

namespace Features.VoiceModule.Passages {
    // The passages that are open on this peer.
    public sealed class VoicePassagesModel {
        private readonly List<VoicePassage> _passages = new();

        public void Add(VoicePassage passage) =>
            _passages.Add(passage);

        public void Remove(VoicePassage passage) =>
            _passages.Remove(passage);

        // The first passage that carries the voice to the listener, if any (VoicePassageRule).
        public bool TryCarry(
            Vector3 mouth,
            Vector3 listener,
            Vector3 listenerBody,
            out Vector3 heardFrom,
            out VoiceSize size) {
            for (int i = 0; i < _passages.Count; i++) {
                VoicePassageRule rule = _passages[i].Rule;
                if (rule.TryCarry(mouth, listener, out heardFrom) == false)
                    continue;

                size = rule.GetSize(mouth, listener, listenerBody);
                return true;
            }

            heardFrom = mouth;
            size = VoiceSize.Same;
            return false;
        }
    }
}
