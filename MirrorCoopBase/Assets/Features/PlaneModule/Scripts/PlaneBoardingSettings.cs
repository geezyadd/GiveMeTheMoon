using System;
using UnityEngine;

namespace Features.PlaneModule {
    // How the plane comes for the player and how they get in and out.
    [Serializable]
    public sealed class PlaneBoardingSettings {
        [Header("The plane comes from below")]
        [Tooltip("From the key to the moment the plane is there for the rope, seconds.")]
        [SerializeField, Min(0.1f)] private float _approachSeconds = 1f;
        [Tooltip("Its speed when it appears behind the player, metres a second.")]
        [SerializeField, Min(0f)] private float _approachSpeed = 60f;
        [Tooltip("Its speed as it is caught, metres a second; it gathers its own again until the player sits.")]
        [SerializeField, Min(0f)] private float _passSpeed = 14f;
        [Tooltip("How far under the player it passes, metres.")]
        [SerializeField, Min(0f)] private float _passDistance = 6.5f;
        [Tooltip("It appears this much lower still and comes up on its way, metres.")]
        [SerializeField, Min(0f)] private float _swoopDepth = 10f;
        [Tooltip("How much free space around its middle it looks for, metres.")]
        [SerializeField, Min(0f)] private float _clearRadius = 3.5f;
        [Tooltip("The called player slows down to a stop over about this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _driftSeconds = 0.35f;
        [Tooltip("The same for a player on their feet, who walked or ran.")]
        [SerializeField, Min(0.01f)] private float _walkStopSeconds = 0.12f;
        [Header("With a floor under the player it climbs out ahead of them")]
        [Tooltip("How far ahead it comes out: the nearest free place between these, metres. Nearer than 14 its tail goes through the player.")]
        [SerializeField, Min(0f)] private float _climbNearest = 15f;
        [SerializeField, Min(0f)] private float _climbFarthest = 42f;
        [Tooltip("How much higher than the player it levels out, metres.")]
        [SerializeField] private float _climbHeight = 4.5f;
        [Tooltip("How deep under that it appears, metres.")]
        [SerializeField, Min(0f)] private float _climbDepth = 26f;
        [Tooltip("Its speed along the course as it appears, metres a second.")]
        [SerializeField, Min(0f)] private float _climbSpeed = 8f;
        [Header("The rope pulls the player onto the plane")]
        [Tooltip("The rope flies out this long before the plane is there, seconds.")]
        [SerializeField, Min(0f)] private float _ropeLeadSeconds = 0.25f;
        [Tooltip("Until the feet touch the plane, seconds.")]
        [SerializeField, Min(0.1f)] private float _pullSeconds = 1.15f;
        [Tooltip("How high over the straight way the player flies, metres, so that they come in over the tail.")]
        [SerializeField, Min(0f)] private float _pullArc = 2.8f;
        [Tooltip("The same, for every metre of the way.")]
        [SerializeField, Min(0f)] private float _pullArcPerMetre = 0.08f;
        [Tooltip("How fast the player lies down along the rope, as a share of the pull.")]
        [SerializeField, Range(0.05f, 1f)] private float _stretchShare = 0.3f;
        [Tooltip("The player swings on the rope this far around it, degrees; it dies away on the way.")]
        [SerializeField, Min(0f)] private float _swingDegrees = 35f;
        [Tooltip("The share of the pull after which the feet swing forward to the plane.")]
        [SerializeField, Range(0f, 0.9f)] private float _feetFromShare = 0.55f;
        [Tooltip("How far the player leans back as the feet go first, degrees.")]
        [SerializeField, Min(0f)] private float _feetLeanDegrees = 35f;
        [Header("Standing at the cabin and hopping in")]
        [Tooltip("On the plane, landing and crouching at the edge of the cabin, seconds.")]
        [SerializeField, Min(0.1f)] private float _standSeconds = 0.5f;
        [SerializeField, Min(0.1f)] private float _hopSeconds = 0.6f;
        [Tooltip("How high the hop goes, metres.")]
        [SerializeField, Min(0f)] private float _hopHeight = 0.5f;
        [Tooltip("A plane with a canopy opens it from this long before the rope pulls the player, seconds; it closes once they sit.")]
        [SerializeField, Min(0f)] private float _canopyLeadSeconds = 0.3f;
        [Header("Jumping out")]
        [Tooltip("From the key to the player's own body again, seconds: the whole clip.")]
        [SerializeField, Min(0.1f)] private float _jumpSeconds = 2.05f;
        [Tooltip("The player moves in the cabin to its edge, seconds.")]
        [SerializeField, Min(0.01f)] private float _climbOutSeconds = 0.6f;
        [Tooltip("Where the hips are then, from the seat, metres: there the hands of the clip, which hold a rail 0.4 m to the left and 0.22 m above the hips, lie on the edge of the cabin.")]
        [SerializeField] private Vector3 _climbOutOffset = new(-0.48f, 0.49f, 0.3f);
        [Tooltip("Up to here the player goes with the plane, the leap over its side included, seconds.")]
        [SerializeField, Min(0f)] private float _leaveSeconds = 1.5f;
        [Tooltip("The push up as the player leaves the plane, metres a second; it is spent by the end of the jump.")]
        [SerializeField, Min(0f)] private float _jumpPush = 2f;
        [Tooltip("Then the player falls behind: the plane's speed is lost over this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _slowDownSeconds = 0.8f;
        [Tooltip("The jump ends early at something this near to the player, metres.")]
        [SerializeField, Min(0f)] private float _jumpBodyRadius = 0.8f;
        [Tooltip("The empty plane blows up this long after the leave key if it has hit nothing, seconds.")]
        [SerializeField, Min(0f)] private float _flyAwaySeconds = 4f;
        [Header("View")]
        [Tooltip("The camera stays with the player up to this share of the hop, then moves off to the plane's view.")]
        [SerializeField, Range(0f, 1f)] private float _viewFromHopShare = 0.4f;
        [Tooltip("How long the camera glides from the player to the plane's view, seconds.")]
        [SerializeField, Min(0f)] private float _viewBlendSeconds = 0.8f;
        [Tooltip("How long it glides back to the player who jumps out, seconds.")]
        [SerializeField, Min(0f)] private float _exitViewBlendSeconds = 0.6f;

        public float ApproachSeconds => _approachSeconds;
        public float ApproachSpeed => _approachSpeed;
        public float PassSpeed => _passSpeed;
        public float PassDistance => _passDistance;
        public float SwoopDepth => _swoopDepth;
        public float ClearRadius => _clearRadius;
        public float DriftSeconds => _driftSeconds;
        public float WalkStopSeconds => _walkStopSeconds;
        public float ClimbNearest => _climbNearest;
        public float ClimbFarthest => _climbFarthest;
        public float ClimbHeight => _climbHeight;
        public float ClimbDepth => _climbDepth;
        public float ClimbSpeed => _climbSpeed;
        public float PullArc => _pullArc;
        public float PullArcPerMetre => _pullArcPerMetre;
        public float StretchShare => _stretchShare;
        public float SwingDegrees => _swingDegrees;
        public float FeetFromShare => _feetFromShare;
        public float FeetLeanDegrees => _feetLeanDegrees;
        public float HopHeight => _hopHeight;
        public float HopSeconds => _hopSeconds;
        public float JumpSeconds => _jumpSeconds;
        public float ClimbOutSeconds => _climbOutSeconds;
        public Vector3 ClimbOutOffset => _climbOutOffset;
        public float LeaveSeconds => _leaveSeconds;
        public float JumpPush => _jumpPush;
        public float SlowDownSeconds => _slowDownSeconds;
        public float JumpBodyRadius => _jumpBodyRadius;
        public float FlyAwaySeconds => _flyAwaySeconds;
        public float ViewBlendSeconds => _viewBlendSeconds;
        public float ExitViewBlendSeconds => _exitViewBlendSeconds;

        // Moments of the way in, seconds from the key.
        public float RopeFrom => Mathf.Max(0f, _approachSeconds - _ropeLeadSeconds);
        public float CanopyFrom => Mathf.Max(0f, _approachSeconds - _canopyLeadSeconds);
        public float StandFrom => _approachSeconds + _pullSeconds;
        public float HopFrom => StandFrom + _standSeconds;
        public float ViewFrom => HopFrom + _hopSeconds * _viewFromHopShare;
        public float Seconds => HopFrom + _hopSeconds;
    }
}
