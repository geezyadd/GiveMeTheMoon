using System;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // How the yellow plane flies past the crew's platform to the cartridge's island, and back.
    [Serializable]
    public sealed class YellowPlaneSettings {
        [Tooltip("Metres a second. A player has to hit it with the rope: much slower than a player's own plane.")]
        [SerializeField, Min(1f)] private float _speed = 13f;
        [Tooltip("How near its middle comes to the middle of the platform, metres: past the ball of air, within the first rope's reach.")]
        [SerializeField, Min(0f)] private float _passDistance = 26f;
        [Tooltip("How much higher than the platform it flies, metres.")]
        [SerializeField] private float _passHeight = 10f;
        [Tooltip("It appears this long before it passes, metres of its way.")]
        [SerializeField, Min(1f)] private float _metersBefore = 160f;
        [Tooltip("The side of the platform it passes on, degrees from the world's forward: 180 is before the shop, where the players stand.")]
        [SerializeField] private float _passSide = 180f;
        [Tooltip("It may pass this far to either side of that, degrees.")]
        [SerializeField, Range(0f, 180f)] private float _passSideSpread = 65f;
        [Tooltip("It ends beside the shop's platform and circles the island this far from the middle, metres: clear of its rocks with the wings, within the first rope's reach.")]
        [SerializeField, Min(0f)] private float _arriveDistance = 31f;
        [Tooltip("It ends this much higher than the platform, metres. Lower than its floor: then the rope takes the riders round its edge, from above it swings them over it.")]
        [SerializeField] private float _arriveHeight = -8f;
        [Tooltip("It is gone this far past the place right beside it, metres: until then its riders have time for the rope.")]
        [SerializeField, Min(0f)] private float _goneAfter = 10f;
        [Tooltip("It goes around everything nearer than this to its middle, metres: its wings are 11.5 m long.")]
        [SerializeField, Min(0f)] private float _leastRoom = 12.5f;
        [Tooltip("With a choice it keeps this far from everything, metres.")]
        [SerializeField, Min(0f)] private float _wideRoom = 16f;
        [Tooltip("How far it leans into a turn, degrees for each degree a second.")]
        [SerializeField, Min(0f)] private float _leanPerTurnSpeed = 2f;
        [SerializeField, Range(0f, 90f)] private float _mostLean = 45f;
        [Tooltip("It rocks from wing to wing this far, degrees.")]
        [SerializeField, Range(0f, 45f)] private float _swayDegrees = 7f;
        [SerializeField, Min(0.1f)] private float _swaySeconds = 3.5f;

        [Header("With somebody on it")]
        [Tooltip("Metres a second.")]
        [SerializeField, Min(1f)] private float _fastSpeed = 40f;
        [Tooltip("To that speed and back, metres a second each second.")]
        [SerializeField, Min(0.1f)] private float _acceleration = 7f;
        [Tooltip("It speeds up this far past the shop's platform at the soonest, metres: until then the others can hook it too.")]
        [SerializeField, Min(0f)] private float _speedUpAfter = 30f;
        [Tooltip("It is slow again this long before it gets to the island or to the end of its way, metres.")]
        [SerializeField, Min(0f)] private float _slowAgainBefore = 30f;
        [Tooltip("With nobody on it it is gone this far past the platform, metres.")]
        [SerializeField, Min(0f)] private float _missedAfter = 90f;

        [Header("Its first flight, only to be seen: it leaves the note")]
        [Tooltip("Metres a second.")]
        [SerializeField, Min(1f)] private float _introSpeed = 50f;
        [Tooltip("How near its middle comes to the middle of the platform, metres.")]
        [SerializeField, Min(0f)] private float _introDistance = 75f;
        [Tooltip("At least so much higher than the platform, metres.")]
        [SerializeField] private float _introHeight = 15f;
        [Tooltip("It appears so far before the platform and is gone so far past it, metres.")]
        [SerializeField, Min(40f)] private float _introReach = 260f;

        [Header("At the island")]
        [Tooltip("It circles the island this much higher than the island, metres: low enough to swing from it round the island's edge, high enough to be seen from the middle.")]
        [SerializeField] private float _circleHeight = -3f;
        [Tooltip("The living players this near to the middle of the island are waited for, metres: also those on the circling plane.")]
        [SerializeField, Min(0f)] private float _crewDistance = 45f;
        [Tooltip("With nobody there it leaves after this long, seconds.")]
        [SerializeField, Min(0f)] private float _emptyWaitSeconds = 5f;
        [Tooltip("The cartridge is taken and somebody is on the plane: it waits this long for the others, seconds.")]
        [SerializeField, Min(0f)] private float _othersWaitSeconds = 10f;
        [Tooltip("Somebody is on the island this long with no plane in the air, seconds, and it comes for them.")]
        [SerializeField, Min(0f)] private float _comeBackSeconds = 5f;

        public float FastSpeed => _fastSpeed;
        public float Acceleration => _acceleration;
        public float SpeedUpAfter => _speedUpAfter;
        public float SlowAgainBefore => _slowAgainBefore;
        public float MissedAfter => _missedAfter;
        public float IntroSpeed => _introSpeed;
        public float IntroDistance => _introDistance;
        public float IntroHeight => _introHeight;
        public float IntroReach => _introReach;
        public float CircleHeight => _circleHeight;
        public float CrewDistance => _crewDistance;
        public float EmptyWaitSeconds => _emptyWaitSeconds;
        public float OthersWaitSeconds => _othersWaitSeconds;
        public float ComeBackSeconds => _comeBackSeconds;
        public float Speed => _speed;
        public float PassDistance => _passDistance;
        public float PassHeight => _passHeight;
        public float MetersBefore => _metersBefore;
        public float PassSide => _passSide;
        public float PassSideSpread => _passSideSpread;
        public float ArriveDistance => _arriveDistance;
        public float ArriveHeight => _arriveHeight;
        public float GoneAfter => _goneAfter;
        public float LeastRoom => _leastRoom;
        public float WideRoom => _wideRoom;
        public float LeanPerTurnSpeed => _leanPerTurnSpeed;
        public float MostLean => _mostLean;
        public float SwayDegrees => _swayDegrees;
        public float SwaySeconds => _swaySeconds;
    }
}
