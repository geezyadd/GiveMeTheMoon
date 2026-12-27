using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // Something a player rides (a plane) that the others' ropes hold on to. It is no network object of its own: a rope on it
    // is hooked to its rider and holds this point while they ride (PlayerGrapple.Handle), so it tows whoever hooked it.
    public sealed class RopeHandle : MonoBehaviour {
        [Tooltip("Where the ropes hold it.")]
        [SerializeField] private Transform _point;
        [Tooltip("A longer rope reels in to this length, metres; the player is towed this far behind.")]
        [SerializeField, Min(1.5f)] private float _towLength = 10f;
        [Tooltip("How fast the rope reels in to the tow length, metres a second.")]
        [SerializeField, Min(0f)] private float _reelSpeed = 8f;
        [Tooltip("The server lets a rope hook this much past its reach, metres: it is large and fast, so the server sees it elsewhere.")]
        [SerializeField, Min(0f)] private float _reachSlack = 12f;

        [Tooltip("Stretched this much past its length, metres, the rope tears: the towed player is stuck behind something, and would be shot out of there.")]
        [SerializeField, Min(1f)] private float _tearStretch = 25f;

        private Vector3 _velocity;
        private float _placedTime;

        // Who rides it; null while nobody does.
        public NetworkIdentity Rider { get; private set; }
        public float TowLength => _towLength;
        public float ReelSpeed => _reelSpeed;
        public float ReachSlack => _reachSlack;
        public float TearStretch => _tearStretch;

        // Placed once a frame, it is carried on along its velocity, so that the physics steps see it move evenly.
        public Vector3 Point => _point.position + _velocity * (Time.time - _placedTime);

        public void Give(NetworkIdentity rider) =>
            Rider = rider;

        // For one that is moved every frame and not by the physics: right after the move.
        public void ReportPlaced(Vector3 velocity) {
            _velocity = velocity;
            _placedTime = Time.time;
        }
    }
}
