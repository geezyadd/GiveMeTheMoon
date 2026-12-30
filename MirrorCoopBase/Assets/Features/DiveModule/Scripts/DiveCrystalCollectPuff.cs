using Features.CharacterMovableModule.Scripts;
using UnityEngine;

namespace Features.DiveModule {
    // The faint puff of particles in the middle of a player's body as a crystal goes into it. It follows one player, so
    // a flying one does not leave it behind.
    public sealed class DiveCrystalCollectPuff : MonoBehaviour {
        [SerializeField] private ParticleSystem _particles;

        private CharacterMovableBase _player;

        public CharacterMovableBase Player => _player;

        public void Follow(CharacterMovableBase player) {
            _player = player;
            transform.position = DiveCrystalTarget.Point(player);
        }

        public void Play(float strength) {
            transform.position = DiveCrystalTarget.Point(_player);
            transform.localScale = Vector3.one * strength;
            _particles.Play(true);
        }

        private void LateUpdate() {
            if (_player == null)
                Destroy(gameObject);
            else
                transform.position = DiveCrystalTarget.Point(_player);
        }
    }
}
