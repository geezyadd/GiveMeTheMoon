using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule.Opening;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule.Gathering {
    // Each peer calls its own player to the platform from the opening until the whole crew has gathered, every time it
    // leaves it too. One still learning to fly far away is left to the tutorial until it comes near; on the platform it has
    // learned enough to get there, so its tutorial is over. Until it first gets there it is also told of the air.
    public sealed class DiveGatheringGuide : MonoBehaviour {
        [SerializeField] private DiveOpening _opening;
        [SerializeField] private OverboardArea _platform;
        [Tooltip("What the marker points at.")]
        [SerializeField] private Transform _markedPoint;

        private IReadOnlyDiveGatheringModel _gathering;
        private DiveGatheringMarkModel _mark;
        private DiveTutorialModel _tutorial;
        private DiveTutorialConfiguration _configuration;
        private CharacterMovableModel _characterMovable;
        private PlayerControlBlockModel _controlBlock;
        private DivePlatformPresence _presence;
        private bool _hasArrived;

        [Inject]
        private void InjectDependencies(IReadOnlyDiveGatheringModel gathering, DiveGatheringMarkModel mark,
                                        DiveTutorialModel tutorial, DiveTutorialConfiguration configuration,
                                        CharacterMovableModel characterMovable, PlayerControlBlockModel controlBlock,
                                        IShipOverboardRule overboardRule) {
            _gathering = gathering;
            _mark = mark;
            _tutorial = tutorial;
            _configuration = configuration;
            _characterMovable = characterMovable;
            _controlBlock = controlBlock;
            _presence = new DivePlatformPresence(_platform, overboardRule);
        }

        private void OnDisable() {
            _mark?.SetTarget(null);
            _mark?.SetFirstFlight(false);
        }

        private void Update() {
            CharacterMovableBase movable = _characterMovable.LocalMovable;
            bool isAway = IsCalling() && movable != null && _controlBlock.IsBlocked == false && IsOnPlatform(movable) == false;
            _mark.SetTarget(isAway && IsLeftByTutorial(movable) ? _markedPoint : null);
            _mark.SetFirstFlight(isAway && _hasArrived == false);
        }

        private bool IsCalling() =>
            _opening.IsOver && _opening.IsSkipped == false && _gathering.IsAvailable
            && _gathering.Phase != DiveGatheringPhase.Gathered;

        private bool IsOnPlatform(CharacterMovableBase movable) {
            if (_presence.IsOn(movable) == false)
                return false;

            _hasArrived = true;
            _tutorial.SetOver(true);
            return true;
        }

        private bool IsLeftByTutorial(CharacterMovableBase movable) =>
            _tutorial.IsOver
            || _platform.DistanceTo(movable.DrivenBody.Position) <= _configuration.GatheringStartDistance;
    }
}
