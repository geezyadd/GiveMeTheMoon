using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Progress {
    // The crew's way through a dive: which tier the shop's stock is open to and the experience that opens the next ones, and how much the trader's ship costs.
    [CreateAssetMenu(fileName = "DiveProgressConfiguration", menuName = "Configurations/Dive/Dive Progress Configuration")]
    public sealed class DiveProgressConfiguration : ScriptableObject {
        [Tooltip("The shop's stock is open to this tier when a run begins: shop nodes of higher tiers wait for experience.")]
        [SerializeField, Min(0)] private int _startTier = 1;
        [Tooltip("The crew's whole experience in a run that opens each next tier, from the one after Start Tier on; rising.")]
        [SerializeField] private int[] _tierExperience = Array.Empty<int>();
        [Tooltip("What the crew has to earn in a run (all crystals sold) for the trader's ship.")]
        [SerializeField, Min(1)] private int _shipGoal = 6000;
        [Header("A new tier opened")]
        [Tooltip("The line in the middle of the screen when a new tier opens new stock.")]
        [SerializeField] private string _noticeTitle = "NEW STOCK";
        [Tooltip("Under it; {0} is the names of what is new.")]
        [SerializeField, TextArea] private string _noticeSubtitle = "{0}\n<size=70%>at the gem dealer</size>";
        [Tooltip("At most this many names; the rest are counted.")]
        [SerializeField, Min(1)] private int _noticeMostNames = 3;
        [SerializeField, Min(0f)] private float _noticeSeconds = 3.5f;
        [Tooltip("How long the light flies from the broken rock to the shop, seconds.")]
        [SerializeField, Min(0.1f)] private float _trailSeconds = 1.6f;
        [Tooltip("How high the light's arc rises over the straight line, a share of the way's length.")]
        [SerializeField, Min(0f)] private float _trailArcShare = 0.2f;
        [Tooltip("The arc rises at least this high, metres: for a short way.")]
        [SerializeField, Min(0f)] private float _trailLeastRise = 1.6f;
        [Tooltip("The light has its full size on a way this long or longer, metres; on a shorter one it is smaller.")]
        [SerializeField, Min(1f)] private float _trailFullSizeDistance = 40f;
        [SerializeField, Range(0.05f, 1f)] private float _trailLeastSize = 0.22f;

        public int StartTier => _startTier;
        public IReadOnlyList<int> TierExperience => _tierExperience;
        public int ShipGoal => _shipGoal;
        public string NoticeTitle => _noticeTitle;
        public string NoticeSubtitle => _noticeSubtitle;
        public int NoticeMostNames => _noticeMostNames;
        public float NoticeSeconds => _noticeSeconds;
        public float TrailSeconds => _trailSeconds;
        public float TrailArcShare => _trailArcShare;
        public float TrailLeastRise => _trailLeastRise;
        public float TrailFullSizeDistance => _trailFullSizeDistance;
        public float TrailLeastSize => _trailLeastSize;
    }
}
