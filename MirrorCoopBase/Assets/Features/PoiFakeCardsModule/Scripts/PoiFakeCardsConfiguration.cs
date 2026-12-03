using Features.ExplosionModule.Configuration;
using Features.PoiFakeCardsModule.Core;
using Mirror;
using UnityEngine;

namespace Features.PoiFakeCardsModule {
    [CreateAssetMenu(fileName = nameof(PoiFakeCardsConfiguration) + "_Default", menuName = "Configurations/PoiFakeCardsModule/" + nameof(PoiFakeCardsConfiguration))]
    public sealed class PoiFakeCardsConfiguration : ScriptableObject {
        [Header("Times, s")]
        [Tooltip("A fake card explodes this long after it is made, wherever it is then.")]
        [SerializeField, Min(0f)] private float _fuseSeconds = 2f;
        [Tooltip("After a wrong card the next set shows this long after the press (never before the fake's blast).")]
        [SerializeField, Min(0f)] private float _newSetDelaySeconds = 4f;
        [Tooltip("A player who sits down at the telescope sees the constellation light up this long after (the view opens in the dark first).")]
        [SerializeField, Min(0f)] private float _seatRevealDelaySeconds = 0.65f;

        [Header("Fake card")]
        [Tooltip("The fake card: a carried item that cannot be stored; registered on every client.")]
        [SerializeField] private NetworkIdentity _fakeCardPrefab;
        [SerializeField] private ExplosionPreset _explosion;

        [Header("Dome")]
        [Tooltip("How long the dome over the telescope island takes to close or open, seconds.")]
        [SerializeField, Min(0f)] private float _domeSeconds = 1f;
        [Tooltip("A player other than the seated one this near the telescope island's middle (across and up), meters, is inside the dome and is pushed out.")]
        [SerializeField, Min(1f)] private float _domeKeepOutRadius = 6.5f;
        [Tooltip("A push goes off this far from the pushed player toward the island's middle, meters, so it throws them outward.")]
        [SerializeField, Min(0f)] private float _domePushOffset = 1f;
        [Tooltip("A player still inside the closed dome is pushed again this often, seconds; until they are out it is not solid.")]
        [SerializeField, Min(0.1f)] private float _domePushRepeatSeconds = 1.5f;
        [Tooltip("The push: an explosion's wave, no damage.")]
        [SerializeField] private ExplosionPreset _domePushExplosion;

        [Header("Charts")]
        [Tooltip("The side of a plate's chart texture, pixels: the lines and stars keep their pixel size, so a smaller texture draws them thicker on the plate.")]
        [SerializeField, Min(16)] private int _chartPixels = 160;

        public PoiFakeCardsTimes Times =>
            new(_fuseSeconds, _newSetDelaySeconds);

        public float FuseSeconds =>
            _fuseSeconds;

        public float SeatRevealDelaySeconds =>
            _seatRevealDelaySeconds;

        public NetworkIdentity FakeCardPrefab =>
            _fakeCardPrefab;

        public ExplosionPreset Explosion =>
            _explosion;

        public float DomeSeconds =>
            _domeSeconds;

        public float DomeKeepOutRadius =>
            _domeKeepOutRadius;

        public float DomePushOffset =>
            _domePushOffset;

        public float DomePushRepeatSeconds =>
            _domePushRepeatSeconds;

        public ExplosionPreset DomePushExplosion =>
            _domePushExplosion;

        public int ChartPixels =>
            _chartPixels;
    }
}
