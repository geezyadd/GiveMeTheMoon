using UnityEngine;

namespace Features.PlayerAnimationModule {
    // The player animator's parameters: the names the controller is built with and the hashes the driver sets. A new
    // parameter is one line here, one in PlayerAnimatorBuilder and one in PlayerAnimationDriver.
    public static class PlayerAnimatorParameters {
        // Floats -1..1: where the walk goes as the body sees it (MoveX to the right, MoveZ forward), as long as the walk
        // input; 0, 0 is standing still.
        public const string MoveXName = "MoveX";
        public const string MoveZName = "MoveZ";
        // Float: how fast the walk clips play (1 walking, faster while sprinting).
        public const string MoveSpeedName = "MoveSpeed";
        // Bool: the body has been off the ground long enough (a jump, a fall, a drift).
        public const string FlyName = "Fly";
        // The layer that shows the fall over the locomotion; the driver fades its weight with Fly.
        public const string FlyLayerName = "Fly";
        // The layer that shows a flight pose over the fall in a long flight; LongFlightPose fades its weight.
        public const string LongFlyLayerName = "LongFly";

        // The layer that shows the push off the floor into a rope flight, over both flight layers, and its state.
        public const string JumpStartLayerName = "JumpStart";
        public const string JumpStartStateName = "JumpStart";
        // The layer that shows a dive off a platform's edge, over the flight layers; DivePose plays it and fades the layer.
        public const string DiveLayerName = "Dive";
        // The layer with the landing on the feet and the somersault; LandingPose plays them and fades the layer.
        public const string LandingLayerName = "Landing";
        public const string LandStateName = "Land";
        public const string FlipStateName = "Flip";
        // The slide after a very fast landing and getting up out of it into a run.
        public const string SlideStateName = "LandingSlide";
        public const string SlideUpStateName = "LandingSlideUp";

        // Trigger: start the slap from its first frame (again, if it is already playing).
        public const string SlapName = "Slap";
        // The layer that shows the slap over the upper body.
        public const string SlapLayerName = "Slap";
        // The slap layer's state that plays the slap.
        public const string SlapStateName = "Slap";

        // The layer that shows an emote over the whole body; its states and triggers (one per emote) are named by the
        // emote catalog's trigger names (EmoteModule's EmoteCatalog).
        public const string EmoteLayerName = "Emote";
        // The state of the emote and action layers that shows nothing.
        public const string EmptyStateName = "Empty";
        // Trigger: stop the emote that plays now (back to the Emote layer's empty state).
        public const string EmoteStopName = "EmoteStop";

        // Trigger: start a melee blow (the hammer) from its first frame.
        public const string MeleeSwingName = "MeleeSwing";
        // Float, degrees from the horizon: where the blow aims (looking down is negative); picks the low, level or high blow.
        public const string SwingAimName = "SwingAim";
        // The layer that shows a melee blow over the upper body.
        public const string MeleeSwingLayerName = "MeleeSwing";

        // The layer that clenches the right hand into a fist (masked to the right fingers); RightFistLayer fades it.
        public const string RightFistLayerName = "RightFist";

        // The long flight layer's state that plays the configuration's flight pose of this index.
        public static string FlightPoseStateName(int index) => "FlightPose" + index;

        // The dive layer's state that plays the configuration's dive of this index.
        public static string DiveStateName(int index) => "Dive" + index;

        // The landing layer's state that plays the configuration's somersault of this index.
        public static string ClipFlipStateName(int index) => "ClipFlip" + index;

        // The landing layer's state that plays the configuration's jump to a near rock of this index.
        public static string RockHopStateName(int index) => "RockHop" + index;

        public static readonly int MoveX = Animator.StringToHash(MoveXName);
        public static readonly int MoveZ = Animator.StringToHash(MoveZName);
        public static readonly int MoveSpeed = Animator.StringToHash(MoveSpeedName);
        public static readonly int Fly = Animator.StringToHash(FlyName);
        public static readonly int JumpStartState = Animator.StringToHash(JumpStartStateName);
        public static readonly int LandState = Animator.StringToHash(LandStateName);
        public static readonly int FlipState = Animator.StringToHash(FlipStateName);
        public static readonly int SlideState = Animator.StringToHash(SlideStateName);
        public static readonly int SlideUpState = Animator.StringToHash(SlideUpStateName);
        public static readonly int EmptyState = Animator.StringToHash(EmptyStateName);
        public static readonly int EmoteStop = Animator.StringToHash(EmoteStopName);
        public static readonly int MeleeSwing = Animator.StringToHash(MeleeSwingName);
        public static readonly int SwingAim = Animator.StringToHash(SwingAimName);
    }
}
