using System;
using UnityEngine;

namespace Features.PlaneModule {
    // Where the camera of the climb-out shot stands at one plane.
    [Serializable]
    public sealed class PlaneExitShotPlace {
        [Tooltip("On: the shot is shown whenever the pilot climbs out; for a hull so big that the player's own camera would be in it. Off: only out of a plane without a wing.")]
        [SerializeField] private bool _isAlwaysShown;
        [Tooltip("Where the camera is, from the seat along the plane's own axes, metres.")]
        [SerializeField] private Vector3 _eye = new(-4.9f, 2.6f, -2.6f);
        [Tooltip("What it looks at, from the seat, metres.")]
        [SerializeField] private Vector3 _target = new(-0.5f, 1f, 0.4f);

        public bool IsAlwaysShown => _isAlwaysShown;
        public Vector3 Eye => _eye;
        public Vector3 Target => _target;
    }
}
