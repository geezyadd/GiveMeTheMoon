using System;
using UnityEngine;

namespace Features.PlayerAnimationModule.Eyes {
    // One look of the eyelids, as turns from their rest (the model's saved pose), in degrees.
    [Serializable]
    public struct EyelidPose {
        [Tooltip("Only for the inspector.")]
        public string Name;
        [Tooltip("The top lid: + closes it down over the eye, - opens it up.")]
        public float Top;
        [Tooltip("The bottom lid: + raises it up over the eye.")]
        public float Bottom;

        public EyelidPose(string name, float top, float bottom) {
            Name = name;
            Top = top;
            Bottom = bottom;
        }

        public static EyelidPose Lerp(EyelidPose from, EyelidPose to, float t) =>
            new(to.Name, Mathf.Lerp(from.Top, to.Top, t), Mathf.Lerp(from.Bottom, to.Bottom, t));
    }
}
