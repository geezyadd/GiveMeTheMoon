using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // The numbers of the first-person view motion: strafe tilt, idle breathing, head bob and look inertia. Only the local
    // player's first-person view moves; nothing here is networked.
    [CreateAssetMenu(menuName = "Game/First Person View Motion Configuration",
        fileName = "FirstPersonViewMotionConfiguration")]
    public sealed class FirstPersonViewMotionConfiguration : ScriptableObject {
        [Tooltip("How long the whole motion takes to fade in or out when the first-person view begins or ends, seconds.")]
        [SerializeField, Min(0.01f)] private float _viewFadeSeconds = 0.2f;
        [Tooltip("The walking speed the motion is measured against, meters per second (the walk stat).")]
        [SerializeField, Min(0.1f)] private float _walkSpeed = 5f;
        [Tooltip("The running speed: at this speed the bob uses its running numbers, meters per second (the sprint stat).")]
        [SerializeField, Min(0.1f)] private float _runSpeed = 8f;

        [Header("Strafe tilt")]
        [Tooltip("The roll at the walking speed sideways, degrees.")]
        [SerializeField, Range(0f, 10f)] private float _strafeMaxTilt = 2f;
        [Tooltip("How long the roll takes to reach its target, seconds.")]
        [SerializeField, Min(0.01f)] private float _strafeSmoothSeconds = 0.15f;

        [Header("Idle breathing")]
        [Tooltip("How far the view rises and sinks, meters.")]
        [SerializeField, Min(0f)] private float _breathHeight = 0.004f;
        [Tooltip("One breath (up and down), seconds.")]
        [SerializeField, Min(0.1f)] private float _breathPeriod = 4f;
        [Tooltip("How far the view nods with the breath, degrees.")]
        [SerializeField, Min(0f)] private float _breathPitch = 0.3f;
        [Tooltip("The nod's own period, different from the breath so it never repeats mechanically, seconds.")]
        [SerializeField, Min(0.1f)] private float _breathPitchPeriod = 5.3f;

        [Header("Head bob")]
        [Tooltip("Walking: how far the view rises and sinks on every step, meters.")]
        [SerializeField, Min(0f)] private float _walkBobHeight = 0.025f;
        [Tooltip("Walking: how far the view sways sideways (once per two steps), meters.")]
        [SerializeField, Min(0f)] private float _walkBobSway = 0.015f;
        [Tooltip("Walking: the length of one step, meters.")]
        [SerializeField, Min(0.1f)] private float _walkStepLength = 2.4f;
        [Tooltip("Running: how far the view rises and sinks on every step, meters.")]
        [SerializeField, Min(0f)] private float _runBobHeight = 0.04f;
        [Tooltip("Running: how far the view sways sideways (once per two steps), meters.")]
        [SerializeField, Min(0f)] private float _runBobSway = 0.025f;
        [Tooltip("Running: the length of one step, meters.")]
        [SerializeField, Min(0.1f)] private float _runStepLength = 3.2f;
        [Tooltip("How long the bob takes to grow when the walk begins and to settle when it stops, seconds.")]
        [SerializeField, Min(0.01f)] private float _bobSmoothSeconds = 0.15f;

        [Header("Look inertia")]
        [Tooltip("How long the view takes to catch up with the mouse, seconds.")]
        [SerializeField, Min(0.001f)] private float _lookLagSeconds = 0.04f;
        [Tooltip("The most the view lags behind the mouse, degrees.")]
        [SerializeField, Min(0f)] private float _lookMaxLag = 2f;

        [Header("Turn roll")]
        [Tooltip("The roll into a mouse turn at the full turn speed and above, degrees. 0 turns it off.")]
        [SerializeField, Range(0f, 10f)] private float _turnRollMax = 2f;
        [Tooltip("The turn speed that gives the full roll, degrees per second.")]
        [SerializeField, Min(1f)] private float _turnRollFullSpeed = 180f;
        [Tooltip("How long the roll takes to follow the turn and to level out after it, seconds.")]
        [SerializeField, Min(0.01f)] private float _turnRollSmoothSeconds = 0.12f;

        public float ViewFadeSeconds => _viewFadeSeconds;
        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => Mathf.Max(_runSpeed, _walkSpeed + 0.01f);
        public float StrafeMaxTilt => _strafeMaxTilt;
        public float StrafeSmoothSeconds => _strafeSmoothSeconds;
        public float BreathHeight => _breathHeight;
        public float BreathPeriod => _breathPeriod;
        public float BreathPitch => _breathPitch;
        public float BreathPitchPeriod => _breathPitchPeriod;
        public float WalkBobHeight => _walkBobHeight;
        public float WalkBobSway => _walkBobSway;
        public float WalkStepLength => _walkStepLength;
        public float RunBobHeight => _runBobHeight;
        public float RunBobSway => _runBobSway;
        public float RunStepLength => _runStepLength;
        public float BobSmoothSeconds => _bobSmoothSeconds;
        public float LookLagSeconds => _lookLagSeconds;
        public float LookMaxLag => _lookMaxLag;
        public float TurnRollMax => _turnRollMax;
        public float TurnRollFullSpeed => _turnRollFullSpeed;
        public float TurnRollSmoothSeconds => _turnRollSmoothSeconds;
    }
}
