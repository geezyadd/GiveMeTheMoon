using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.DiveModule.Opening;
using Features.GrappleModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule {
    // Teaches the local player to move between the rocks, from the end of the opening until it has walked over a rock
    // for the first time: aim at a rock, click or hold to get to it, stand on it, walk. Each peer teaches its own player; nothing
    // is synced. Not in a run that starts at the shop.
    public sealed class DiveTutorial : MonoBehaviour {
        private const float NOT_HOOKED = -1f;

        [SerializeField] private DiveOpening _opening;

        private DiveTutorialConfiguration _configuration;
        private DiveTutorialModel _model;
        private CharacterMovableModel _characterMovable;
        private PlayerControlBlockModel _controlBlock;
        private GrappleConfiguration _grappleConfiguration;
        private IGameCameraService _gameCameraService;
        private DiveTutorialRockFinder _rockFinder;
        private DiveTutorialRockAim _rockAim;
        private PlayerGrapple _grapple;
        private float _hookedSeconds = NOT_HOOKED;
        private float _walkedSeconds;

        [Inject]
        private void InjectDependencies(DiveTutorialConfiguration configuration, DiveTutorialModel model,
                                        CharacterMovableModel characterMovable, PlayerControlBlockModel controlBlock,
                                        GrappleConfiguration grappleConfiguration, IGameCameraService gameCameraService) {
            _configuration = configuration;
            _model = model;
            _characterMovable = characterMovable;
            _controlBlock = controlBlock;
            _grappleConfiguration = grappleConfiguration;
            _gameCameraService = gameCameraService;
            _rockFinder = new DiveTutorialRockFinder(configuration);
            _model.SetOver(false);
        }

        private void OnDisable() =>
            _model?.Set(DiveTutorialStep.None, null);

        private void Update() {
            if (_opening.IsOver == false)
                return;

            if (_opening.IsSkipped || _model.IsOver || _walkedSeconds >= _configuration.WalkSeconds) {
                _model.SetOver(true);
                enabled = false;
                return;
            }

            CharacterMovableBase movable = _characterMovable.LocalMovable;
            Camera camera = _gameCameraService.OutputCamera;
            if (movable == null || camera == null || _controlBlock.IsBlocked || TryGetGrapple(movable) == false) {
                _model.Set(DiveTutorialStep.None, null);
                return;
            }

            Teach(movable, camera.transform);
        }

        private void Teach(CharacterMovableBase movable, Transform view) {
            Vector3 body = _grapple.Body.Position;
            DiveAsteroid hooked = HookedRock();
            DiveAsteroid rock = hooked != null ? hooked : _rockFinder.Find(body);
            if (rock == null) {
                _model.Set(DiveTutorialStep.None, null);
                return;
            }

            _hookedSeconds = hooked == null ? NOT_HOOKED : Mathf.Max(_hookedSeconds, 0f) + Time.deltaTime;
            SurfaceStance stance = movable.SurfaceStance;
            if (stance.IsStanding && stance.Walk != Vector3.zero)
                _walkedSeconds += Time.deltaTime;

            var situation = new DiveTutorialSituation(stance.IsStanding, _grapple.Anchor.IsPlanted,
                DiveTutorialRockFinder.DistanceToSurface(rock, body) <= _configuration.NearRockDistance,
                _rockAim.IsAimedAt(rock, view), _hookedSeconds);
            _model.Set(DiveTutorialStepRule.Select(situation, _configuration.ClickOnlySeconds), rock.transform);
        }

        private DiveAsteroid HookedRock() =>
            _grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) && target != null
                ? target.GetComponent<DiveAsteroid>()
                : null;

        private bool TryGetGrapple(CharacterMovableBase movable) {
            if (_grapple == null && movable.TryGetComponent(out _grapple))
                _rockAim = new DiveTutorialRockAim(new GrappleAim(_grappleConfiguration, _grapple.netIdentity),
                    _configuration.AimLostSeconds);

            return _grapple != null && _grapple.Body != null;
        }
    }
}
