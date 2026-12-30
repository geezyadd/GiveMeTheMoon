using System.Reflection;
using Features.PlayerAnimationModule;

namespace Features.PlayerBodyModule.Editor.JitterRecording {
    // What the feet of the standing body do while it turns, read from the private state of its steps.
    public sealed class RecordedTurnSteps {
        public const string Header = "turn_standing,turn_foot,turn_progress,turn_left,turn_right,turn_left_lift,turn_right_lift,"
                                     + "turn_speed,turn_still,body_behind,body_turn_speed";

        private const BindingFlags PrivateField = BindingFlags.Instance | BindingFlags.NonPublic;

        private readonly FieldInfo _poseField = typeof(PlayerAnimationDriver).GetField("_turnSteps", PrivateField);
        private readonly FieldInfo _stepsField = typeof(TurnStepPose).GetField("_steps", PrivateField);
        private readonly FieldInfo _foot = typeof(TurnSteps).GetField("_steppingFoot", PrivateField);
        private readonly FieldInfo _progress = typeof(TurnSteps).GetField("_stepProgress", PrivateField);
        private readonly FieldInfo _speed = typeof(TurnSteps).GetField("_turnSpeed", PrivateField);
        private readonly FieldInfo _still = typeof(TurnSteps).GetField("_stillSeconds", PrivateField);
        private readonly FieldInfo _standingTurnField = typeof(PlayerRagdollBody).GetField("_standingTurn", PrivateField);
        private readonly FieldInfo _bodyTurnField = typeof(StandingBodyTurn).GetField("_turn", PrivateField);
        private readonly FieldInfo _bodySpeed = typeof(BodyTurn).GetField("_speed", PrivateField);
        private readonly PlayerRagdollBody _body;
        private readonly PlayerAnimationDriver _driver;

        public RecordedTurnSteps(PlayerRagdollBody body) {
            _body = body;
            _driver = body.GetComponentInChildren<PlayerAnimationDriver>(true);
        }

        // The steps are made on the player's first frames: until then the cells hold zeros and no foot (-1).
        public void Write(CsvLog log) {
            var pose = (TurnStepPose)_poseField.GetValue(_driver);
            var steps = pose != null ? (TurnSteps)_stepsField.GetValue(pose) : new TurnSteps();
            log.Add(pose != null && pose.IsStanding).Add((int)_foot.GetValue(steps)).Add((float)_progress.GetValue(steps))
                .Add(steps.GetDegrees(TurnSteps.Left)).Add(steps.GetDegrees(TurnSteps.Right))
                .Add(steps.GetLift(TurnSteps.Left)).Add(steps.GetLift(TurnSteps.Right))
                .Add((float)_speed.GetValue(steps)).Add((float)_still.GetValue(steps));

            object standingTurn = _standingTurnField.GetValue(_body);
            var turn = standingTurn != null ? (BodyTurn)_bodyTurnField.GetValue(standingTurn) : null;
            log.Add(turn?.Behind ?? 0f).Add(turn != null ? (float)_bodySpeed.GetValue(turn) : 0f);
        }
    }
}
