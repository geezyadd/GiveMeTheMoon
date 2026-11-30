using FMODUnity;
using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.Configurations {
    // How a constellation is found: how exactly the view must be lined up with it, how long its chart then stays on the
    // screen so the players see they found it, and how fast it leaves the screen before the lines light up.
    [CreateAssetMenu(fileName = nameof(ConstellationSearchConfiguration) + "_Default", menuName = "Configurations/ConstellationSearch/" + nameof(ConstellationSearchConfiguration))]
    public sealed class ConstellationSearchConfiguration : ScriptableObject {
        [Tooltip("The view is lined up with the constellation while its middle is within this angle of the constellation's middle, degrees.")]
        [SerializeField, Range(0.1f, 10f)] private float _alignAngleDegrees = 0.75f;
        [Tooltip("How long the view must stay lined up without a break for the constellation to be found, so sweeping over it finds nothing, seconds.")]
        [SerializeField, Min(0f)] private float _alignHoldSeconds = 0.5f;
        [Tooltip("How long a found constellation's chart stays on the screen before it starts to fade, so the players see they found it, seconds.")]
        [SerializeField, Min(0f)] private float _foundHoldSeconds = 1.5f;
        [Tooltip("How long the chart takes to fade in, and to fade off the screen; a found constellation lights up only after it is off, seconds.")]
        [SerializeField, Min(0f)] private float _chartFadeSeconds = 0.25f;

        [Tooltip("In a row of searches: from a found constellation being fully lit (its whole reveal played) to the next one to find, or to the end, seconds.")]
        [SerializeField, Min(0f)] private float _afterRevealSeconds = 2f;

        [Tooltip("Played at once to the player who lined the chart up with the constellation. Empty: silence.")]
        [SerializeField] private EventReference _matchSound;

        public EventReference MatchSound => _matchSound;
        public float AlignAngleDegrees => _alignAngleDegrees;
        public float AlignHoldSeconds => _alignHoldSeconds;
        public float FoundHoldSeconds => _foundHoldSeconds;
        public float AfterRevealSeconds => _afterRevealSeconds;
        public float ChartFadeSeconds => _chartFadeSeconds;
        // From a constellation being found to its lines starting to light up.
        public float FoundRevealDelaySeconds => _foundHoldSeconds + _chartFadeSeconds;
    }
}
