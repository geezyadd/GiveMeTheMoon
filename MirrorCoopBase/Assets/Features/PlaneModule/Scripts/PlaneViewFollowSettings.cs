using System;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneViewFollowSettings {
        [Tooltip("How much the camera is left behind when the plane changes its speed or course: seconds of the change. 0: it sits still behind it.")]
        [SerializeField, Min(0f)] private float _lagSeconds = 0.55f;
        [Tooltip("How long it takes to catch up, seconds.")]
        [SerializeField, Min(0.01f)] private float _catchUpSeconds = 0.35f;
        [Tooltip("It is never left farther behind, metres.")]
        [SerializeField, Min(0f)] private float _mostMetres = 10f;
        [Header("Boost")]
        [Tooltip("How much farther behind the camera stands in a boost, metres.")]
        [SerializeField, Min(0f)] private float _boostDistance = 4f;
        [Tooltip("How much wider the view is in a boost, degrees.")]
        [SerializeField, Range(0f, 40f)] private float _boostWidening = 18f;
        [Tooltip("How hard the view shakes in a full boost, all the while; the player's screen shake setting counts.")]
        [SerializeField, Min(0f)] private float _boostShake = 2.2f;
        [Tooltip("How fast it shakes, a share of the usual shake's pace.")]
        [SerializeField, Min(0f)] private float _boostShakeFrequency = 1.3f;

        public float LagSeconds => _lagSeconds;
        public float CatchUpSeconds => _catchUpSeconds;
        public float MostMetres => _mostMetres;
        public float BoostDistance => _boostDistance;
        public float BoostWidening => _boostWidening;
        public float BoostShake => _boostShake;
        public float BoostShakeFrequency => _boostShakeFrequency;
    }
}
