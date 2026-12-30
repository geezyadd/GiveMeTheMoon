using Features.GrappleModule;
using Features.PlayerBodyModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The player on one ride, on every peer: their own body sleeps and a figure is seen in its place, pulled onto the
    // plane by the rope, hopping into the cabin, sitting there, jumping out. The capsule goes along with it, so the camera and the crew find them there.
    public sealed class PlanePilot {
        private const float FirstBlendSeconds = 0.7f;
        private const float ReachBlendSeconds = 0.35f;
        private const float LandBlendSeconds = 0.25f;
        private const float LandBrakeSeconds = 0.1f;
        private const float HopBlendSeconds = 0.18f;
        private const float SitBlendSeconds = 0.3f;
        private const float JumpBlendSeconds = 0.3f;
        // The share of the hop after which the legs go into the cabin.
        private const float SitFromHopShare = 0.45f;

        private readonly PlaneBoardingSettings _settings;
        private readonly PlaneSeat _seat;
        private readonly PlayerRagdollBody _body;
        private readonly LayerMask _solid;
        private readonly PlanePilotFigure _figure;
        private readonly PlaneBoardingRope _rope;
        private readonly PlaneBoardingMotion _boarding;
        private readonly Vector3 _hipsOffset;
        private readonly Quaternion _bodyRotation;
        // Keeps the view where it was as the body fell asleep; it is gone by the end of the pull.
        private readonly Vector3 _viewShift;

        private Vector3 _hips;
        // On the plane, in its own space: the hips last frame, and where the present stage took them over.
        private Vector3 _hipsOnPlane;
        private Vector3 _takenOver;
        // How fast the hips move over the plane, a second; the landing brakes from it.
        private Vector3 _speedOnPlane;
        private PlaneBoardingStage _stage;
        private PlaneJumpMotion _jump;
        private float _jumped;
        private float _exitShare;
        private int _state;

        // The player's speed at the end of the jump; what their body goes on with.
        public Vector3 Velocity { get; private set; }
        public Vector3 Hips => _figure.Hips;
        // In the jump: no longer on the plane.
        public bool IsOffPlane => _jump != null && _jumped > _settings.LeaveSeconds;

        public PlanePilot(PlanePilotFigure prefab, PlaneBoardingSettings settings, GrappleConfiguration ropeLook, PlaneSeat seat,
            PlayerRagdollBody body, ShownBodyMotion shown, Transform capsule, Vector3 eyeShift, bool isStanding, LayerMask solid) {
            _settings = settings;
            _seat = seat;
            _body = body;
            _solid = solid;
            _bodyRotation = Quaternion.Euler(0f, capsule.eulerAngles.y, 0f);
            _figure = Object.Instantiate(prefab, capsule.position, _bodyRotation);
            _rope = new PlaneBoardingRope(_figure.Rope, ropeLook);
            Transform hips = _figure.HipsOf(body.Model);
            _hips = hips.position;
            Vector3 shownEye = capsule.position + eyeShift;
            // The player stays turned the way they were; the rope turns them to the plane on the way.
            Quaternion startRotation = _figure.RotationWithHips(WaitState(isStanding), hips.rotation);
            _boarding = new PlaneBoardingMotion(settings, startRotation, shown.WorldSpeed(hips.name), isStanding);
            _figure.transform.rotation = startRotation;
            _figure.TakeFrom(shown);
            _figure.BodySpot.SetPositionAndRotation(capsule.position, _bodyRotation);
            _seat.Take(_figure.BodySpot);
            // The sleeping body lies at rest on its capsule, not as it was shown.
            _hipsOffset = Quaternion.Inverse(_bodyRotation) * (hips.position - capsule.position);
            _viewShift = shownEye - (_hips - _bodyRotation * _hipsOffset);
        }

        public void Shift(Vector3 delta) {
            _hips += delta;
            _jump?.Shift(delta);
        }

        public void StepBoarding(float seconds, bool isStanding, Vector3 drift, PlaneVehicle vehicle) {
            PlaneBoardingStage stage = _boarding.StageAt(seconds);
            bool isNewStage = stage != _stage;
            _stage = stage;
            if (isNewStage)
                _takenOver = _hipsOnPlane;

            ShowStage(stage, _boarding.HopShare(seconds), isStanding);
            _figure.Blend(Time.deltaTime);
            if (stage == PlaneBoardingStage.Land)
                StandOnPlane(seconds, isNewStage, vehicle);
            else if (stage == PlaneBoardingStage.Hop)
                _figure.PlaceHips(_boarding.Hop(seconds, _takenOver, vehicle), vehicle.transform.rotation);
            else
                Place(_boarding.Pull(seconds, _hips + drift, vehicle));

            Vector3 onPlane = vehicle.transform.InverseTransformPoint(_figure.Hips);
            if (stage != PlaneBoardingStage.Land && Time.deltaTime > 0f)
                _speedOnPlane = (onPlane - _hipsOnPlane) / Time.deltaTime;

            _hipsOnPlane = onPlane;
            float viewKept = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(_settings.ApproachSeconds, _settings.StandFrom, seconds));
            KeepBody(_figure.Hips + _viewShift * viewKept);
            DrawRope(seconds, stage, vehicle.StandPoint.position);
            _figure.KeepShown(Time.deltaTime);
        }

        private static int WaitState(bool isStanding) =>
            isStanding ? PlanePilotFigure.StandState : PlanePilotFigure.DriftState;

        private void ShowStage(PlaneBoardingStage stage, float hopShare, bool isStanding) {
            if (stage == PlaneBoardingStage.Wait)
                Show(WaitState(isStanding), FirstBlendSeconds);
            else if (stage == PlaneBoardingStage.Land)
                Show(PlanePilotFigure.LandState, LandBlendSeconds);
            else if (stage != PlaneBoardingStage.Hop)
                Show(PlanePilotFigure.PulledState, ReachBlendSeconds);
            else if (hopShare < SitFromHopShare)
                Show(PlanePilotFigure.HopState, HopBlendSeconds);
            else
                Show(PlanePilotFigure.PilotState, SitBlendSeconds);
        }

        // The feet on the plane's back; what was left of the way there is made up as they come down.
        private void StandOnPlane(float seconds, bool isNewStage, PlaneVehicle vehicle) {
            _figure.Stand(vehicle.StandPoint.position, _boarding.StandRotation(seconds, vehicle));
            Transform plane = vehicle.transform;
            if (isNewStage)
                _takenOver -= plane.InverseTransformPoint(_figure.Hips);

            _takenOver = Vector3.SmoothDamp(_takenOver, Vector3.zero, ref _speedOnPlane, LandBrakeSeconds, float.PositiveInfinity, Time.deltaTime);
            _figure.PlaceHips(_figure.Hips + plane.TransformVector(_takenOver), _figure.transform.rotation);
        }

        private void DrawRope(float seconds, PlaneBoardingStage stage, Vector3 hook) {
            bool isHeld = stage == PlaneBoardingStage.Reach || stage == PlaneBoardingStage.Pull;
            if (isHeld == false) {
                _rope.Hide();
                return;
            }

            _figure.ReachFor(hook, Mathf.SmoothStep(0f, 1f, (seconds - _settings.RopeFrom) / ReachBlendSeconds), Time.deltaTime);
            _rope.Draw(_figure.Hand, hook);
        }

        public void StepFlying(PlaneVehicle vehicle) {
            _rope.Hide();
            Show(PlanePilotFigure.PilotState, SitBlendSeconds);
            _figure.Blend(Time.deltaTime);
            _figure.Place(vehicle.Seat.position, vehicle.transform.rotation);
            KeepBody(vehicle.Seat.position);
            _figure.KeepShown(Time.deltaTime);
        }

        // The plane flies on with this velocity; this share of it is left to the player at the end, who comes upright
        // facing that way.
        public void BeginJump(PlaneVehicle vehicle, Vector3 velocity, float exitShare, float yaw) {
            _jump = new PlaneJumpMotion(_settings, vehicle, velocity, exitShare, yaw);
            _exitShare = exitShare;
            Velocity = velocity;
            _jumped = 0f;
            Show(PlanePilotFigure.JumpOutState, JumpBlendSeconds);
        }

        // True once the jump is over: its time is up or the player, off the plane, has met something.
        public bool StepJump(float deltaTime) {
            Vector3 before = _figure.Hips;
            _jumped += deltaTime;
            _figure.Blend(deltaTime);
            Place(_jump.Step(_jumped, deltaTime));
            _figure.KeepShown(deltaTime);
            Vector3 way = _figure.Hips - before;
            if (_jumped > _settings.LeaveSeconds && Physics.SphereCast(before, _settings.JumpBodyRadius, way.normalized,
                    out RaycastHit hit, way.magnitude, _solid, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<PlaneVehicle>() == null) {
                Velocity = Vector3.ProjectOnPlane(Velocity, hit.normal) * _exitShare;
                KeepBody(before + way.normalized * hit.distance);
                return true;
            }

            // The clip's own fall goes on in the body.
            if (deltaTime > 0f)
                Velocity = way / deltaTime;

            KeepBody(_figure.Hips);
            return _jumped >= _settings.JumpSeconds;
        }

        // The player's own body is back, in the figure's pose. Moved away by the server meanwhile, it stays where it is.
        // The figure eases into it; null when there is nothing to ease into.
        public PlaneBodyReturn End(Vector3 velocity, bool wakesBody) {
            _seat.Release(velocity, wakesBody);
            _rope.Hide();
            if (wakesBody == false) {
                Discard();
                return null;
            }

            _figure.GiveTo(_body.Model);
            return new PlaneBodyReturn(_figure, _body.Model, velocity);
        }

        public void Discard() {
            if (_figure != null)
                Object.Destroy(_figure.gameObject);
        }

        private void Show(int state, float blendSeconds) {
            if (_state == state)
                return;

            _state = state;
            _figure.Show(state, blendSeconds);
        }

        private void Place(Pose hips) =>
            _figure.Place(hips.position, hips.rotation);

        private void KeepBody(Vector3 hips) {
            _figure.BodySpot.SetPositionAndRotation(hips - _bodyRotation * _hipsOffset, _bodyRotation);
            _seat.Follow(_figure.BodySpot);
        }
    }
}
