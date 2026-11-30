using System.Collections.Generic;
using Features.BehaviourTreeModule.Network;
using Features.PirateModule.Body;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Brain {
    // Runs the pirate's tree on the server (NetworkBtTreeRunner). The spawn service tells it its home island before
    // the pirate is spawned, so the tree gets the patrol's islands when it is built. Its island claims go when the brain
    // stops.
    public sealed class PirateTreeRunner : NetworkBtTreeRunner<PirateTree> {
        [SerializeField] private PirateBodyDriver _driver;
        [SerializeField] private PirateDrift _drift;
        [SerializeField] private PirateHealth _health;
        [SerializeField] private PirateWeaponHand _weaponHand;

        private PirateIslandClaims _claims;
        private IReadOnlyList<PiratePatrolIsland> _islands = System.Array.Empty<PiratePatrolIsland>();
        private int _homeIsland = -1;
        private float _attackDistance;
        private PirateBrainBody _body;

        [Inject]
        private void InjectClaims(PirateIslandClaims claims) =>
            _claims = claims;

        [Server]
        public void ServerSetIsland(PirateIsland island) {
            _islands = island.PatrolIslands();
            _homeIsland = island.HomeIndex();
            _attackDistance = island.AttackDistance;
        }

        public override void OnStopServer() {
            base.OnStopServer();
            if (_body != null)
                _claims.Release(_body);
            _body = null;
        }

        protected override object[] TreeArguments() {
            _body = new PirateBrainBody(_driver, _drift, _health, _weaponHand, _islands, _homeIsland, _attackDistance);
            return new object[] { _body };
        }
    }
}
