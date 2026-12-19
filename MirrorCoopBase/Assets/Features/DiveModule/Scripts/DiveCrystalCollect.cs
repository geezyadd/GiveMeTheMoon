using System.Collections.Generic;
using Features.AudioModule;
using Features.CameraModule.Contracts;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.DiveModule {
    // A crystal reaching a player is felt: on every peer a faint puff shows in the player's body (and the body
    // flashes with the crystal's glow, if that is on), and the local player's view jolts the way the crystal flew,
    // only that player hears it and the counter on the HUD grows (DiveCrystalCountModel).
    public sealed class DiveCrystalCollect : MonoBehaviour {
        private const float KICK_ROLL_SHARE = 0.5f;
        // A crystal from the side still lifts the view by this share of the kick.
        private const float LEAST_LIFT = 0.5f;

        [SerializeField] private DiveCrystalCollectPuff _puff;

        private readonly List<DiveCrystalCollectPuff> _puffs = new();
        private readonly DiveCrystalPitchClimb _pitch = new();
        private DiveAsteroidFieldConfiguration _configuration;
        private ICameraKickService _cameraKick;
        private ILocalViewDirectionSource _view;
        private DiveCrystalCountModel _count;
        private IAudioService _audio;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, ICameraKickService cameraKick,
            ILocalViewDirectionSource view, DiveCrystalCountModel count, IAudioService audio) {
            _audio = audio;
            _count = count;
            _configuration = configuration;
            _cameraKick = cameraKick;
            _view = view;
        }

        // Flown: the direction the crystal came in. Strength 1 is an average crystal, price what the trader pays for it.
        public void Collect(CharacterMovableBase player, Vector3 flown, float strength, int price) {
            PuffOf(player).Play(strength);
            if (_configuration.IsCollectFlashOn && player.TryGetComponent(out IBodyFlash body))
                body.Flash(_configuration.CollectFlashColor * strength, _configuration.CollectFlashSeconds);
            if (player.isLocalPlayer) {
                Kick(flown, strength);
                _count.Arrive(price);
                PlaySound();
            }
        }

        private void PlaySound() =>
            _audio.PlayOneShot2D(_configuration.CollectSound, _pitch.Next(Time.time, _configuration.CollectPitchStepSemitones,
                _configuration.CollectPitchMaxSemitones, _configuration.CollectPitchResetSeconds));

        private void OnDestroy() =>
            _count?.ForgetFlying();

        private DiveCrystalCollectPuff PuffOf(CharacterMovableBase player) {
            // A puff goes with its player.
            _puffs.RemoveAll(puff => puff == null);
            foreach (DiveCrystalCollectPuff puff in _puffs)
                if (puff.Player == player)
                    return puff;

            DiveCrystalCollectPuff created = Instantiate(_puff);
            SceneManager.MoveGameObjectToScene(created.gameObject, gameObject.scene);
            created.Follow(player);
            _puffs.Add(created);
            return created;
        }

        private void Kick(Vector3 flown, float strength) {
            float degrees = _configuration.CollectKickDegrees * strength;
            float side = Vector3.Dot(flown, _view.Right);
            float lift = Mathf.Max(Mathf.Abs(Vector3.Dot(flown, _view.Forward)), LEAST_LIFT);
            _cameraKick.AddKick(new Vector3(-lift * degrees, side * degrees, -side * degrees * KICK_ROLL_SHARE),
                _configuration.CollectKickSeconds);
        }
    }
}
