using System;
using Features.WatcherModule.Core;
using UnityEngine;

namespace Features.WatcherModule.Body {
    // One clip of the watcher's controller: its state is named after the clip (WatcherClip), the motion gives its length.
    [Serializable]
    public sealed class WatcherClipBinding {
        [SerializeField] private WatcherClip _clip;
        [SerializeField] private AnimationClip _motion;

        public WatcherClip Clip => _clip;
        public AnimationClip Motion => _motion;
    }
}
