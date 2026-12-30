using System;
using System.Collections.Generic;
using Features.CameraModule.Contracts;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.GameCoreModule.Contracts;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.CameraModule.Scripts.Shake {
    // The view's jolts: every kick asked for turns the look pivot once per frame, after the look rig has posed it and
    // before the camera brain reads it, scaled by the player's camera shake setting. They end with the gameplay and on
    // every scene load.
    public sealed class CameraKickSystem : ICameraKickService, IInitializable, IDisposable, IGameplaySession {
        private readonly IGameCameraService _gameCameraService;
        private readonly GameCameraModel _gameCameraModel;
        private readonly CameraShakeModel _cameraShakeModel;
        private readonly List<CameraKick> _kicks = new();

        public CameraKickSystem(IGameCameraService gameCameraService, GameCameraModel gameCameraModel,
            CameraShakeModel cameraShakeModel) {
            _gameCameraService = gameCameraService;
            _gameCameraModel = gameCameraModel;
            _cameraShakeModel = cameraShakeModel;
        }

        public void Initialize() {
            _gameCameraService.LookApplied += OnLookApplied;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void Dispose() {
            _gameCameraService.LookApplied -= OnLookApplied;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        public void AddKick(Vector3 eulerDegrees, float seconds) =>
            _kicks.Add(new CameraKick(eulerDegrees, seconds));

        public void CleanupGameplay() =>
            _kicks.Clear();

        public void RestartGameplay() =>
            _kicks.Clear();

        private void OnLookApplied() {
            Transform pivot = _gameCameraModel.ViewPivot;
            if (_kicks.Count == 0 || pivot == null)
                return;

            Vector3 sum = Vector3.zero;
            for (int i = _kicks.Count - 1; i >= 0; i--) {
                CameraKick kick = _kicks[i];
                kick.Advance(Time.deltaTime);
                if (kick.IsOver) {
                    _kicks.RemoveAt(i);
                    continue;
                }
                sum += kick.EulerDegrees;
            }

            float scale = _cameraShakeModel.StrengthScale;
            if (scale > 0f)
                pivot.localRotation *= Quaternion.Euler(sum * scale);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) =>
            _kicks.Clear();
    }
}
