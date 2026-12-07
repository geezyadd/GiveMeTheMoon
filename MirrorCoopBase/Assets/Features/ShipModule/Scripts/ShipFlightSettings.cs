using UnityEngine;

namespace Features.ShipModule.Scripts {
    [CreateAssetMenu(fileName = "ShipFlightConfig_Default", menuName = "Game/Ship Flight Config")]
    public sealed class ShipFlightSettings : ScriptableObject {
        [SerializeField] private ShipFlightMode _flightMode = ShipFlightMode.TravelInSpace;
        [Tooltip("The cruise speed changes by at most this much per second when the throttle moves or the cruise starts (m/s²).")]
        [SerializeField] private float _cruiseAcceleration = 8f;
        [SerializeField] private float _dodgeRange = 4f;
        [SerializeField] private float _turnRate = 80f;
        [Tooltip("The helm turn eases in and out over about this long, so tapping left / right does not jerk the ship (s).")]
        [SerializeField] private float _turnSmoothSeconds = 0.35f;
        [SerializeField] private float _cruiseSpeed = 14f;
        [SerializeField] private float _bankDegrees = 22f;
        [SerializeField] private float _swayStiffness = 10f;
        [SerializeField] private float _swayDamping = 0.32f;
        [Tooltip("In flight an item let go over the deck up to this height above the deck surface under it falls onto the deck and flies with the ship (m).")]
        [SerializeField] private float _cargoCatchMaxHeight = 6f;
        [Tooltip("A pilot on a client sends its helm steer to the server at most this often (s).")]
        [SerializeField] private float _helmSteerSendSeconds = 0.03f;
        [Tooltip("Sitting at the helm or standing up, the screen goes black this fast, the camera cuts in the dark (s).")]
        [SerializeField, Min(0f)] private float _helmViewCoverSeconds = 0.25f;
        [Tooltip("Pressing to sit at the helm or stand up, the request goes in the dark; the screen stays black up to this long for the seat's answer (s).")]
        [SerializeField, Min(0f)] private float _helmSeatAnswerWaitSeconds = 0.5f;
        [Tooltip("Then the screen comes back this fast (s).")]
        [SerializeField, Min(0f)] private float _helmViewUncoverSeconds = 0.4f;

        [Tooltip("In flight, a ship slowed to below this cruise speed hangs in the air and rocks gently (m/s).")]
        [SerializeField, Min(0f)] private float _hoverRockMaxSpeed = 0.5f;
        [Tooltip("The hanging ship's rocking fades in and out over this long (s).")]
        [SerializeField, Min(0.05f)] private float _hoverRockFadeSeconds = 1.5f;
        [Tooltip("The hanging ship rocks from side to side by this much each way (degrees).")]
        [SerializeField, Min(0f)] private float _hoverRockRollDegrees = 1.2f;
        [Tooltip("One side-to-side rock takes this long (s).")]
        [SerializeField, Min(0.5f)] private float _hoverRockRollSeconds = 5f;
        [Tooltip("The hanging ship also dips bow and stern by this much each way (degrees).")]
        [SerializeField, Min(0f)] private float _hoverRockPitchDegrees = 0.3f;
        [Tooltip("One bow-and-stern dip takes this long (s).")]
        [SerializeField, Min(0.5f)] private float _hoverRockPitchSeconds = 7.3f;

        public float HoverRockMaxSpeed => _hoverRockMaxSpeed;
        public float HoverRockFadeSeconds => Mathf.Max(0.05f, _hoverRockFadeSeconds);
        public float HoverRockRollDegrees => _hoverRockRollDegrees;
        public float HoverRockRollSeconds => Mathf.Max(0.5f, _hoverRockRollSeconds);
        public float HoverRockPitchDegrees => _hoverRockPitchDegrees;
        public float HoverRockPitchSeconds => Mathf.Max(0.5f, _hoverRockPitchSeconds);

        public ShipFlightMode FlightMode =>
            _flightMode == ShipFlightMode.None ? ShipFlightMode.TravelInSpace : _flightMode;

        public float CruiseAcceleration => Mathf.Max(0f, _cruiseAcceleration);
        public float DodgeRange => Mathf.Max(0f, _dodgeRange);
        public float TurnRate => Mathf.Max(10f, _turnRate);
        public float TurnSmoothSeconds => Mathf.Max(0f, _turnSmoothSeconds);
        public float CruiseSpeed => Mathf.Max(0f, _cruiseSpeed);
        public float BankDegrees => _bankDegrees;
        public float SwayStiffness => Mathf.Max(0.5f, _swayStiffness);
        public float SwayDamping => Mathf.Clamp(_swayDamping, 0.05f, 0.95f);
        public float CargoCatchMaxHeight => _cargoCatchMaxHeight;
        public float HelmSteerSendSeconds => Mathf.Max(0f, _helmSteerSendSeconds);
        public float HelmViewCoverSeconds => _helmViewCoverSeconds;
        public float HelmViewUncoverSeconds => _helmViewUncoverSeconds;
        public float HelmSeatAnswerWaitSeconds => _helmSeatAnswerWaitSeconds;
    }
}
