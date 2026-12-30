using Features.GrabModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // On every player: while they are fainted, a crewmate near them holds the interact button and gives them a share of
    // the air in their own tank.
    public sealed class CrewmateAirShare : InteractableBase {
        [SerializeField] private PlayerLifeBody _body;
        [SerializeField] private PlayerOxygen _oxygen;
        [Tooltip("What the crewmate aims at: a trigger around the body, on only while the player is fainted.")]
        [SerializeField] private Collider _zone;

        private OxygenConfiguration _configuration;
        private IRunLog _runLog;

        public override bool IsHeldWithInteract => true;

        private bool IsFainted => _body.Life != null && _body.Life.IsFainted && _body.LifeState == PlayerLifeState.Alive;

        [Inject]
        private void InjectDependencies(OxygenConfiguration configuration, IRunLog runLog) {
            _configuration = configuration;
            _runLog = runLog;
        }

        private void Awake() =>
            _zone.enabled = false;

        private void Update() =>
            _zone.enabled = isLocalPlayer == false && IsFainted;

        public override bool CanUse(NetworkIdentity user, GrabController grab) {
            if (user == netIdentity || IsFainted == false)
                return false;

            return user.TryGetComponent(out PlayerLifeBody helper) && helper.LifeState == PlayerLifeState.Alive
                && helper.Life.IsFainted == false && user.TryGetComponent(out PlayerOxygen air) && air.Tank != null
                && OxygenRule.IsEmpty(air.Tank.Oxygen) == false;
        }

        public override bool TryGetHoldSeconds(GrabController grab, out float seconds) {
            seconds = _configuration.ShareHoldSeconds;
            return true;
        }

        // The air wakes the player (FaintService).
        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            PlayerOxygen helper = user.GetComponent<PlayerOxygen>();
            float shared = OxygenRule.SharedAir(helper.Tank.Oxygen, _configuration.SharedAirShare, _oxygen.Tank.TankSeconds);
            helper.ServerSpend(shared);
            _oxygen.ServerSetOxygen(shared);
            _runLog.Write("shared_air", user.GetComponent<PlayerLifeBody>().Key, $"with={_body.Key} air={shared:0.0} left={helper.Tank.Oxygen:0.0}");
        }
    }
}
