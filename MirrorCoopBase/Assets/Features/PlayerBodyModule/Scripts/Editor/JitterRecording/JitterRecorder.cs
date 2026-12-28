using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts.MovementControls;
using Features.FloatingControllerModule;
using Features.PlayerAnimationModule;
using Mirror;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.PlayerBodyModule.Editor.JitterRecording {
    // TEMPORARY, to catch the body's jitter: while the game plays in the editor, records the local player to
    // Logs/Jitter/<time>_*.csv: every drawn frame (camera, eye, body as drawn), every physics step (limbs, their targets,
    // the ground, the controls) and every touch of a limb. Delete the folder once the jitter is found.
    public sealed class JitterRecorder {
        private const float FlushSeconds = 0.5f;
        private const string Xyz = "{0}_x,{0}_y,{0}_z";
        private const string Xyzw = "{0}_x,{0}_y,{0}_z,{0}_w";

        private static JitterRecorder _running;

        private readonly RecordedPlayer _player;
        private readonly CsvLog _frames;
        private readonly CsvLog _steps;
        private readonly CsvLog _touches;
        private int _lastFrame = -1;
        private int _stepsSinceFrame;
        private float _nextFlush;

        [InitializeOnLoadMethod]
        private static void Watch() =>
            EditorApplication.update += WatchForPlayer;

        private static void WatchForPlayer() {
            bool canRecord = EditorApplication.isPlaying && NetworkClient.localPlayer != null;
            if (_running != null && (canRecord == false || _running._player.Ragdoll == null
                                                        || _running._player.Body.gameObject != NetworkClient.localPlayer.gameObject)) {
                _running.Stop();
                _running = null;
            }

            if (_running == null && canRecord && NetworkClient.localPlayer.TryGetComponent(out PlayerRagdollBody body) && body.IsAwake)
                _running = new JitterRecorder(new RecordedPlayer(body.gameObject));
        }

        private JitterRecorder(RecordedPlayer player) {
            _player = player;
            string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Logs", "Jitter");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
            _frames = new CsvLog(path + "_frames.csv", FrameHeader());
            _steps = new CsvLog(path + "_steps.csv", StepHeader());
            _touches = new CsvLog(path + "_touches.csv",
                "time,limb,other,separation,impulse," + string.Format(Xyz, "point") + "," + string.Format(Xyz, "normal"));
            RenderPipelineManager.beginContextRendering += OnFrame;
            _player.Sampler.PoseSampled += OnStep;
            foreach (RagdollLimb limb in _player.Ragdoll.Limbs)
                limb.Touching += OnTouching;

            Debug.Log($"[Jitter] recording to {path}_*.csv");
        }

        private void Stop() {
            RenderPipelineManager.beginContextRendering -= OnFrame;
            if (_player.Sampler != null)
                _player.Sampler.PoseSampled -= OnStep;
            if (_player.Ragdoll != null)
                foreach (RagdollLimb limb in _player.Ragdoll.Limbs)
                    if (limb != null)
                        limb.Touching -= OnTouching;

            _frames.Dispose();
            _steps.Dispose();
            _touches.Dispose();
            Debug.Log("[Jitter] recording stopped");
        }

        private static string FrameHeader() =>
            "frame,time,fixed_time,real_time,dt,real_dt,steps,gc,camera," + Columns(Xyz, "cam", "cam_angles") + ",fov,"
            + Columns(Xyz, "eye", "eye_offset") + ",eye_weight," + Columns(Xyz, "capsule") + ",look_yaw,look_pitch,pose_yaw,"
            + Columns(Xyz, "carrier", "carrier_angles");

        private string StepHeader() {
            var header = new StringBuilder("time,frame,look_yaw,look_pitch,pose_yaw,grounded,since_ground,drop,behind,control,"
                                           + "weightless,held,knocked,drifting,launched,sliding,landing,on_rock,sprint,"
                                           + "move_x,move_z,move_speed,clip_time,carrier_id," + Columns(Xyz, "wish", "ground",
                                               "normal", "capsule", "capsule_velocity", "carrier") + "," + RecordedTurnSteps.Header
                                           + "," + RecordedLanding.Header);
            foreach (RagdollLimb limb in _player.Ragdoll.Limbs)
                header.Append(',').Append(Columns(Xyz, limb.name, limb.name + "_v", limb.name + "_spin", limb.name + "_pose"))
                    .Append(',').Append(string.Format(Xyzw, limb.name + "_q"))
                    .Append(',').Append(string.Format(Xyzw, limb.name + "_pose_q")).Append(',').Append(limb.name).Append("_pose_height");

            return header.ToString();
        }

        private static string Columns(string format, params string[] names) =>
            string.Join(",", Array.ConvertAll(names, name => string.Format(format, name)));

        // The limbs' drawn places follow the fixed columns, in the limbs' order: x, y, z and the rotation.
        private void OnFrame(ScriptableRenderContext context, List<Camera> cameras) {
            if (_lastFrame == Time.frameCount || _player.Body == null || _player.Cameras?.OutputCamera == null)
                return;

            _lastFrame = Time.frameCount;
            Camera camera = _player.Cameras.OutputCamera;
            ICarrier carrier = _player.Movable.DrivenBody?.Rider?.Carrier;
            _frames.Add(Time.frameCount).Add(Time.time).Add(Time.fixedTime).Add(Time.realtimeSinceStartup)
                .Add(Time.deltaTime).Add(Time.unscaledDeltaTime).Add(_stepsSinceFrame).Add(GC.CollectionCount(0))
                .Add(_player.Cameras.ActiveId).Add(camera.transform.position).Add(camera.transform.eulerAngles)
                .Add(camera.fieldOfView).Add(_player.Eye.position).Add(_player.EyeOffset).Add(_player.EyeWeight)
                .Add(_player.Body.transform.position).Add(_player.Movable.ShownLookYaw).Add(_player.Movable.ShownLookPitch)
                .Add(_player.Sampler.ShownFacingYaw).Add(carrier?.DrawnPosition ?? Vector3.zero)
                .Add(carrier?.DrawnRotation.eulerAngles ?? Vector3.zero);
            foreach (RagdollLimb limb in _player.Ragdoll.Limbs)
                _frames.Add(limb.transform.position).Add(limb.transform.rotation);

            _frames.EndLine();
            _stepsSinceFrame = 0;
            if (Time.realtimeSinceStartup < _nextFlush)
                return;

            _nextFlush = Time.realtimeSinceStartup + FlushSeconds;
            _frames.Flush();
            _steps.Flush();
            _touches.Flush();
        }

        // At the start of a physics step: the limbs as the last step left them, the targets and the ground it had.
        private void OnStep(float deltaTime) {
            _stepsSinceFrame++;
            AddState();
            Animator animator = _player.Sampler.Animator;
            ICarrier carrier = _player.Movable.DrivenBody?.Rider?.Carrier;
            IMovementControls controls = _player.Movable.ActiveControls;
            Rigidbody capsule = _player.Movable.Body;
            _steps.Add(animator.GetFloat(PlayerAnimatorParameters.MoveX)).Add(animator.GetFloat(PlayerAnimatorParameters.MoveZ))
                .Add(animator.GetFloat(PlayerAnimatorParameters.MoveSpeed)).Add(animator.GetCurrentAnimatorStateInfo(0).normalizedTime)
                .Add(carrier?.CarrierId ?? 0).Add(controls?.ReadWish() ?? Vector3.zero).Add(_player.Ground.GroundPoint)
                .Add(_player.Ground.GroundNormal).Add(capsule.position).Add(capsule.linearVelocity)
                .Add(carrier?.PoseNow.position ?? Vector3.zero);
            _player.TurnSteps.Write(_steps);
            _player.Landing.Write(_steps);
            foreach (RagdollLimb limb in _player.Ragdoll.Limbs) {
                Rigidbody body = limb.Rigidbody;
                _steps.Add(body.position).Add(body.linearVelocity).Add(body.angularVelocity).Add(limb.Target.OffsetFromRoot)
                    .Add(body.rotation).Add(limb.Target.RotationInParent).Add(limb.Target.Height);
            }

            _steps.EndLine();
        }

        private void AddState() {
            var movable = _player.Movable;
            _steps.Add(Time.fixedTime).Add(Time.frameCount).Add(movable.ShownLookYaw).Add(movable.ShownLookPitch)
                .Add(_player.Sampler.ShownFacingYaw).Add(_player.Ground.IsGrounded).Add(_player.Ground.SecondsSinceGrounded)
                .Add(_player.LegReachDrop).Add(_player.GroundBehind).Add(_player.Ragdoll.ControlFactor)
                .Add(_player.Ragdoll.IsWeightless).Add(movable.IsHeld).Add(movable.IsKnockedDown).Add(movable.IsDrifting)
                .Add(movable.IsLaunched).Add(movable.IsCatchSliding).Add(movable.FloorLanding.IsActive)
                .Add(movable.SurfaceStance.IsActive).Add(movable.ActiveControls?.SprintHeld ?? false);
        }

        private void OnTouching(RagdollLimb limb, Collision collision) {
            float impulse = collision.impulse.magnitude;
            for (int i = 0; i < collision.contactCount; i++) {
                ContactPoint contact = collision.GetContact(i);
                _touches.Add(Time.fixedTime).Add(limb.name).Add(collision.collider.name).Add(contact.separation).Add(impulse)
                    .Add(contact.point).Add(contact.normal);
                _touches.EndLine();
            }
        }
    }
}
