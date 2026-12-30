using System;
using System.Collections.Generic;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.GrappleModule;
using Features.HandWeaponModule.Scripts;
using Features.HintModule.Contracts;
using Features.InputModule.Realization.Scripts.Generated;
using Features.WeaponModule.Scripts.Impacts;
using Features.WeaponModule.Scripts.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.AbilityModule {
    // The local player's ability keys: held, the ability of the slot is aimed and AbilityAimPreview shows where it will go
    // off; let go, it is thrown there. A short press throws at once. The rope's button calls it off, and so does whatever
    // takes the controls away (a window, death, a seat, a knockdown).
    public sealed class LocalAbilityInput : NetworkBehaviour {
        private static readonly IReadOnlyList<HintType> AIMING_HINTS = new[] { HintType.AbilityThrow, HintType.AbilityCancel };

        [SerializeField] private PlayerAbilities _abilities;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrabController _grab;
        [SerializeField] private AbilityAimPreview _previewPrefab;
        [Tooltip("Abilities are thrown from this high over the body's position, metres.")]
        [SerializeField] private float _throwHeight = 0.5f;

        private readonly AbilityAimer _aimer = new();
        private readonly WeaponHolderColliders _ownColliders = new();
        private IInputService _inputService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private PlayerActionLockModel _actionLock;
        private IGameCameraService _gameCameraService;
        private IWeaponImpactLookup _impactLookup;
        private GrappleButtonClaim _grappleButton;
        private FlightHintModel _hints;
        private AbilityAimPreview _preview;
        private int _aimedSlot = AbilitySlots.NONE;

        private bool IsAiming => _aimedSlot != AbilitySlots.NONE;

        [Inject]
        private void InjectDependencies(IInputService inputService, PlayerControlBlockModel playerControlBlockModel,
            PlayerActionLockModel actionLock, IGameCameraService gameCameraService, IWeaponImpactLookup impactLookup,
            GrappleButtonClaim grappleButton, FlightHintModel hints) {
            _hints = hints;
            _grappleButton = grappleButton;
            _impactLookup = impactLookup;
            _actionLock = actionLock;
            _inputService = inputService;
            _playerControlBlockModel = playerControlBlockModel;
            _gameCameraService = gameCameraService;
        }

        public override void OnStartLocalPlayer() {
            _inputService.Ability1.Started += AimFirst;
            _inputService.Ability1.Canceled += ThrowFirst;
            _inputService.Ability2.Started += AimSecond;
            _inputService.Ability2.Canceled += ThrowSecond;
            _inputService.HandHold.Started += StopAiming;
            _gameCameraService.CameraMoved += ShowAim;
        }

        public override void OnStopLocalPlayer() {
            _inputService.Ability1.Started -= AimFirst;
            _inputService.Ability1.Canceled -= ThrowFirst;
            _inputService.Ability2.Started -= AimSecond;
            _inputService.Ability2.Canceled -= ThrowSecond;
            _inputService.HandHold.Started -= StopAiming;
            _gameCameraService.CameraMoved -= ShowAim;
            StopAiming();
            if (_preview != null)
                Destroy(_preview.gameObject);
        }

        private void AimFirst() => Aim(0);
        private void AimSecond() => Aim(1);
        private void ThrowFirst() => Throw(0);
        private void ThrowSecond() => Throw(1);

        private void Aim(int slot) {
            if (IsAiming || CanUse() == false || _abilities.OwnerFindReady(slot) == null)
                return;

            // The player outlives the scenes and the preview does not: it goes with the lobby.
            if (_preview == null)
                _preview = Instantiate(_previewPrefab);

            _preview.Hide();
            _aimedSlot = slot;
            _ownColliders.Collect(_impactLookup, netId, _grab.Held);
            _hints.SetAimingHints(AIMING_HINTS);
        }

        private void Throw(int slot) {
            if (slot != _aimedSlot)
                return;

            HandWeaponDefinition ability = _abilities.OwnerFindReady(slot);
            if (CanUse() && ability != null)
                _abilities.OwnerUse(slot, FindAim(ability));

            StopAiming();
        }

        private void StopAiming() {
            if (IsAiming == false)
                return;

            _aimedSlot = AbilitySlots.NONE;
            _hints.SetAimingHints(Array.Empty<HintType>());
            if (_preview != null)
                _preview.Hide();
        }

        // Once the camera stands where it is drawn, so the preview does not lag behind it.
        private void ShowAim() {
            if (IsAiming == false)
                return;

            HandWeaponDefinition ability = _abilities.OwnerFindReady(_aimedSlot);
            if (ability == null || CanUse() == false) {
                StopAiming();
                return;
            }

            _grappleButton.Hold();
            _preview.Show(FindAim(ability), _abilities.OwnerReachOf(ability), _abilities.ColorOf(ability));
        }

        private AbilityAim FindAim(HandWeaponDefinition ability) =>
            _aimer.Find(_gameCameraService.OutputCamera.transform, _movable.transform.position + _movable.transform.up * _throwHeight,
                ability.Weapon.Projectile.RangeMeters, ability.CrosshairLayers, _ownColliders.Colliders);

        private bool CanUse() =>
            _playerControlBlockModel.IsBlocked == false && _actionLock.IsLocked == false && _movable.IsHeld == false
            && _movable.IsKnockedDown == false;
    }
}
