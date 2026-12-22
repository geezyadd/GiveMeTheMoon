using UnityEngine;

namespace Features.DiveModule.Progress {
    // The crew's way through a dive: which rock tier the shop's stock is open to, and how much the trader's ship costs.
    [CreateAssetMenu(fileName = "DiveProgressConfiguration", menuName = "Configurations/Dive/Dive Progress Configuration")]
    public sealed class DiveProgressConfiguration : ScriptableObject {
        [Tooltip("The shop's stock is open to this rock tier when a run begins: shop nodes of higher tiers wait until a " +
            "rock of their tier is broken.")]
        [SerializeField, Min(0)] private int _startTier = 1;
        [Tooltip("What the crew has to earn in a run (all crystals sold) for the trader's ship.")]
        [SerializeField, Min(1)] private int _shipGoal = 6000;
        [Header("A new tier opened")]
        [Tooltip("The line in the middle of the screen when a new tier opens new stock.")]
        [SerializeField] private string _noticeTitle = "NEW STOCK";
        [SerializeField] private string _noticeSubtitle = "at the gem dealer";
        [SerializeField, Min(0f)] private float _noticeSeconds = 3.5f;
        [Tooltip("How long the light flies from the broken rock to the shop, seconds.")]
        [SerializeField, Min(0.1f)] private float _trailSeconds = 1.6f;
        [Tooltip("How high the light's arc rises over the straight line, a share of the way's length.")]
        [SerializeField, Min(0f)] private float _trailArcShare = 0.2f;

        public int StartTier => _startTier;
        public int ShipGoal => _shipGoal;
        public string NoticeTitle => _noticeTitle;
        public string NoticeSubtitle => _noticeSubtitle;
        public float NoticeSeconds => _noticeSeconds;
        public float TrailSeconds => _trailSeconds;
        public float TrailArcShare => _trailArcShare;
    }
}
