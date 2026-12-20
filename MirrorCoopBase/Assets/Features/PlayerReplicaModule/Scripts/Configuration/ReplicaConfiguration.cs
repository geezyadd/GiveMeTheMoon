using Features.PlayerReplicaModule.Correction;
using UnityEngine;

namespace Features.PlayerReplicaModule.Configuration {
    // How players' bodies are synced: how often the owner sends its state, and how a remote copy is pulled toward it.
    // Start values; change them deliberately and write "was -> now".
    [CreateAssetMenu(fileName = nameof(ReplicaConfiguration) + "_Default", menuName = "Configurations/PlayerReplica/" + nameof(ReplicaConfiguration))]
    public sealed class ReplicaConfiguration : ScriptableObject {
        [Header("Sending")]
        [Tooltip("State packets a second while the owner moves or anything in the packet changes.")]
        [SerializeField, Min(1f)] private float _packetRate = 30f;
        [Tooltip("State packets a second while the owner stands still and nothing changes: a sign of life.")]
        [SerializeField, Min(0.1f)] private float _restingPacketRate = 5f;
        [Tooltip("Below this speed, m/s, the owner counts as standing still.")]
        [SerializeField, Min(0f)] private float _restingSpeed = 0.05f;

        [Header("Copy delay")]
        [Tooltip("How far in the past a copy shows its owner, seconds: a packet is applied when the server time reaches its stamp plus this. Then a copy stops and turns where its owner did instead of running past and sliding back. A packet older than this is applied at once.")]
        [SerializeField, Min(0f)] private float _copyDelaySeconds = 0.1f;

        [Header("Placement")]
        [Tooltip("After the server moved a body (a respawn, a map change, a world shift), how long a copy waits at most for its owner's first packet sent after the move, seconds. Older packets would pull it back to where the player was.")]
        [SerializeField, Min(0f)] private float _placementWaitSeconds = 1f;

        [Header("Visual catch-up")]
        [Tooltip("A jump of a copy's body at least this long, metres, is hidden: the model and the nameplate stay where they were and catch up with the body.")]
        [SerializeField, Min(0f)] private float _visualCatchUpThreshold = 0.05f;
        [Tooltip("A jump longer than this, metres (a respawn, a move to a station), is shown as it is: sliding across the map would look worse.")]
        [SerializeField, Min(0f)] private float _visualCatchUpMaxDistance = 10f;
        [Tooltip("How long the model takes to catch up with the body, seconds.")]
        [SerializeField, Min(0.01f)] private float _visualCatchUpSeconds = 0.1f;

        [Header("Correction")]
        [Tooltip("Share of the horizontal error removed per physics step.")]
        [SerializeField, Range(0f, 1f)] private float _pullShare = 0.1f;
        [Tooltip("While the owner presses no walk key: below this horizontal error, metres, the copy is not pulled at all.")]
        [SerializeField, Min(0f)] private float _restingTolerance = 0.15f;
        [Tooltip("While the owner presses no walk key: share of the horizontal error removed per physics step, so a copy that ran a little past slides back unnoticed.")]
        [SerializeField, Range(0f, 1f)] private float _restingPullShare = 0.02f;
        [Tooltip("Below this vertical error, metres, the height is left to the copy's own physics.")]
        [SerializeField, Min(0f)] private float _heightToleranceStart = 0.3f;
        [Tooltip("From this vertical error, metres, the vertical pull works at full strength.")]
        [SerializeField, Min(0f)] private float _heightToleranceFull = 0.6f;
        [Tooltip("The largest vertical move per physics step, metres.")]
        [SerializeField, Min(0f)] private float _heightStepLimit = 0.1f;
        [Tooltip("How far ahead the target is moved along the packet's velocity at most, seconds.")]
        [SerializeField, Min(0f)] private float _leadLimitSeconds = 0.15f;
        [Tooltip("Past this error, metres, the copy is moved to the target at once.")]
        [SerializeField, Min(0f)] private float _teleportDistance = 3f;
        [Tooltip("The same for a body the rope or the drift carries: this many seconds of its owner's way, when that is more than the distance above.")]
        [SerializeField, Min(0f)] private float _carriedTeleportSeconds = 0.25f;
        [Tooltip("How long owner and copy may disagree on standing or flying, seconds, before the vertical dead zone is dropped.")]
        [SerializeField, Min(0f)] private float _groundMismatchSeconds = 0.5f;

        public float PacketInterval => 1f / _packetRate;
        public float RestingPacketInterval => 1f / _restingPacketRate;
        public float RestingSpeed => _restingSpeed;
        public float CopyDelaySeconds => _copyDelaySeconds;
        public float PlacementWaitSeconds => _placementWaitSeconds;
        public float VisualCatchUpThreshold => _visualCatchUpThreshold;
        public float VisualCatchUpMaxDistance => _visualCatchUpMaxDistance;
        public float VisualCatchUpSeconds => _visualCatchUpSeconds;

        public BodyCorrectionSettings CorrectionSettings =>
            new() {
                PullShare = _pullShare,
                RestingTolerance = _restingTolerance,
                RestingPullShare = _restingPullShare,
                HeightToleranceStart = _heightToleranceStart,
                HeightToleranceFull = _heightToleranceFull,
                HeightStepLimit = _heightStepLimit,
                LeadLimitSeconds = _leadLimitSeconds,
                TeleportDistance = _teleportDistance,
                CarriedTeleportSeconds = _carriedTeleportSeconds,
                GroundMismatchSeconds = _groundMismatchSeconds
            };
    }
}
