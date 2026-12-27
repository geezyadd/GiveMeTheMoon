using System;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.ViewMotion;
using Features.GameCoreModule.Contracts;
using Features.ScreenShakeModule;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using Zenject;

namespace Features.CameraModule.Scripts.Services {
    public sealed class GameCameraService : IGameCameraService, IInitializable, IDisposable, IGameplaySession {
        private const int LivePriority = 100;
        private const int StandbyPriority = 10;
        private const string SHIP_VIEW_PIVOT_NAME = "ShipViewPivot";
        private const string SHIP_VIEW_EYE_NAME = "ShipViewEye";
        private const string ORBIT_HOLD_ANCHOR_NAME = "OrbitHoldAnchor";

        private readonly GameCameraModel _model;
        private readonly CameraCatalog _catalog;
        private readonly ScreenShakeModel _screenShakeModel;
        private readonly FreeCameraModel _freeCameraModel;
        private readonly CinematicCameraModel _cinematicCameraModel;
        private readonly CameraViewMotion _viewMotion;

        private Transform _root;
        private Camera _output;
        private CinemachineBrain _brain;
        private CameraLookRig _lookRig;
        public static Action AfterPresent;

        private static GameCameraService _presenting;

        public event Action LookApplied;
        public event Action CameraMoved;

        public GameCameraService(
            GameCameraModel model,
            CameraCatalog catalog,
            ScreenShakeModel screenShakeModel,
            FreeCameraModel freeCameraModel,
            CinematicCameraModel cinematicCameraModel,
            CameraViewMotion viewMotion) {
            _model = model;
            _catalog = catalog;
            _screenShakeModel = screenShakeModel;
            _freeCameraModel = freeCameraModel;
            _cinematicCameraModel = cinematicCameraModel;
            _viewMotion = viewMotion;
        }

        public string ActiveId => _model.ActiveId;
        public bool IsShipView => _model.IsShipView;

        public Camera OutputCamera {
            get {
                EnsureOutputCamera();
                return _output;
            }
        }

        public void Initialize() {
            SceneManager.sceneLoaded += OnSceneLoaded;
            _presenting = this;
            InstallPresentHook();
            SpawnIdleCameras();
        }

        public void Dispose() {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_presenting == this)
                _presenting = null;

            TearDownCameras();
        }

        public void CleanupGameplay() {
            EndShipView();
            TearDownCameras();
            SpawnIdleCameras();
        }

        public void RestartGameplay() {
            EndShipView();
            Transform follow = _model.Follow;
            Transform lookAt = _model.LookAt;
            Transform eye = _model.Eye;
            string activeId = _model.ActiveId;
            CleanupGameplay();
            if (follow != null)
                BindToLocalPlayer(follow, lookAt, eye);
            if (string.IsNullOrEmpty(activeId) == false)
                BlendTo(activeId, 0f);
        }

        public void Register(GameCamera camera) {
            _model.Register(camera);
            ApplyBinding(camera);
        }

        public void Unregister(GameCamera camera) {
            _model.Unregister(camera);
        }

        public bool TryGet(string id, out GameCamera camera) {
            return _model.TryGet(id, out camera);
        }

        public void BindToLocalPlayer(Transform follow, Transform lookAt, Transform eye) {
            EnsureRoot();
            EnsureLookPivot();

            _model.Follow = follow;
            _model.LookAt = lookAt;
            _model.Eye = eye;

            foreach (GameCamera camera in _model.Cameras.Values)
                ApplyBinding(camera);

            if (string.IsNullOrEmpty(_model.ActiveId))
                BlendTo(_catalog != null ? _catalog.StartupCameraId : CameraIds.TPCamera, 0f);
        }

        // The look pivot is parented to the current target (CameraLookRig): detach it first, or a target that leaves takes
        // the pivot down with it and the cameras fall back to a new pivot at the world origin.
        public void RetargetOrbit(Transform follow) {
            ReturnLookPivotToRoot();
            _model.ReturnsToFirstPersonAfterLock = false;
            _model.Follow = follow;
            _model.LookAt = follow;
            _model.Eye = follow;
            foreach (GameCamera camera in _model.Cameras.Values)
                ApplyBinding(camera);
        }

        public void HoldOrbit() {
            EnsureRoot();
            EnsureLookPivot();
            if (_model.OrbitHoldAnchor == null) {
                GameObject anchorObject = new GameObject(ORBIT_HOLD_ANCHOR_NAME);
                anchorObject.transform.SetParent(_root, false);
                _model.OrbitHoldAnchor = anchorObject.transform;
            }

            Transform anchor = _model.OrbitHoldAnchor;
            Transform pivot = _model.LookPivot;
            anchor.SetPositionAndRotation(pivot.position, pivot.rotation);
            RetargetOrbit(anchor);
        }

        public void ClearLocalPlayer() {
            ReturnLookPivotToRoot();
            _model.ReturnsToFirstPersonAfterLock = false;
            _model.Follow = null;
            _model.LookAt = null;
            _model.Eye = null;

            foreach (GameCamera camera in _model.Cameras.Values)
                ApplyBinding(camera);
        }

        public void BlendTo(string id, float duration = -1f) {
            if (_model.TryGet(id, out GameCamera next) == false || next == null)
                return;

            EnsureBrain();
            float blendTime = duration >= 0f
                ? duration
                : _catalog != null ? _catalog.DefaultBlendSeconds : 0.45f;
            if (_brain != null) {
                _brain.DefaultBlend = blendTime <= 0.001f
                    ? new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f)
                    : new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, blendTime);
            }

            foreach (GameCamera camera in _model.Cameras.Values)
                camera.SetPriority(camera == next ? LivePriority : StandbyPriority);

            _model.ActiveId = id;
        }

        public void ToggleFpAndTp() {
            if (IsShipView || _model.IsThirdPersonLocked || _model.IsFirstPersonLocked)
                return;

            string next = ActiveId == CameraIds.FPCamera ? CameraIds.TPCamera : CameraIds.FPCamera;
            BlendTo(next);
        }

        public void SetThirdPersonLock(bool isLocked) {
            if (_model.IsThirdPersonLocked == isLocked)
                return;

            _model.IsThirdPersonLocked = isLocked;
            if (_model.IsFirstPersonLocked)
                return;

            bool isOwnView = IsShipView == false && ReferenceEquals(_model.FixedViewEye, null);
            if (isLocked) {
                _model.ReturnsToFirstPersonAfterLock = isOwnView && ActiveId == CameraIds.FPCamera;
                if (_model.ReturnsToFirstPersonAfterLock)
                    BlendTo(CameraIds.TPCamera);
                return;
            }

            bool returns = _model.ReturnsToFirstPersonAfterLock;
            _model.ReturnsToFirstPersonAfterLock = false;
            if (returns && isOwnView && ActiveId == CameraIds.TPCamera)
                BlendTo(CameraIds.FPCamera);
        }

        public void SetFirstPersonLock(bool isLocked) {
            if (_model.IsFirstPersonLocked == isLocked)
                return;

            _model.IsFirstPersonLocked = isLocked;
            if (isLocked) {
                bool cameFromFirstPerson = _model.ReturnsToFirstPersonAfterLock || ActiveId == CameraIds.FPCamera;
                _model.ReturnsToFirstPersonAfterLock = false;
                _model.CameraIdBeforeFirstPersonLock = cameFromFirstPerson ? CameraIds.FPCamera : CameraIds.TPCamera;
                BlendTo(CameraIds.FPCamera, 0f);
                return;
            }

            string previousId = _model.CameraIdBeforeFirstPersonLock;
            _model.CameraIdBeforeFirstPersonLock = null;
            // A camera chosen meanwhile (a dead player's) is left alone.
            if (ActiveId != CameraIds.FPCamera)
                return;

            _model.ReturnsToFirstPersonAfterLock = _model.IsThirdPersonLocked && previousId == CameraIds.FPCamera;
            BlendTo(_model.IsThirdPersonLocked ? CameraIds.TPCamera : previousId, 0f);
        }

        public void BeginFixedView(Transform eye) {
            if (_model.FixedViewEye == null)
                _model.CameraIdBeforeFixedView = _model.ActiveId;

            _model.FixedViewEye = eye;
            BlendTo(CameraIds.FPCamera, 0f);
        }

        // The station may be going away with its map: the look pivot on its eye leaves it first, or it goes along.
        public void EndFixedView() {
            if (ReferenceEquals(_model.FixedViewEye, null))
                return;

            ReturnLookPivotToRoot();
            _model.FixedViewEye = null;
            string previousId = _model.CameraIdBeforeFixedView;
            _model.CameraIdBeforeFixedView = null;
            if (string.IsNullOrEmpty(previousId) == false)
                BlendTo(previousId, 0f);
        }

        public void BeginShipView(Transform anchor) =>
            BeginShipView(anchor, Vector3.back * _catalog.ShipViewDistance, _catalog.ShipViewStartPitch, false);

        public void BeginShipView(Transform anchor, Vector3 eyeOffset, float startPitch, bool goesOverTheTop,
            float blendSeconds = 0f) {
            if (anchor == null || _model.TryGet(CameraIds.ShipCamera, out GameCamera shipCamera) == false)
                return;

            _model.ShipViewEyeOffset = eyeOffset;
            _model.IsShipViewOverTheTop = goesOverTheTop;
            _model.ShipViewRoll = 0f;
            _model.ShipViewStartPitch = startPitch;
            EnsureShipViewPivot();
            if (_model.IsShipView == false && ActiveId != CameraIds.ShipCamera)
                _model.CameraIdBeforeShipView = ActiveId;

            _model.ShipViewAnchor = anchor;
            ApplyBinding(shipCamera);
            BlendTo(CameraIds.ShipCamera, blendSeconds);
        }

        // With no blend time both ways are a cut: the caller hides it (the helm covers it with the black screen). A pivot gone with its ship
        // is made again for the next view. A camera chosen meanwhile (a dead player's) is left alone.
        public void RollShipView(float degrees) =>
            _model.ShipViewRoll = degrees;

        public void EndShipView(float blendSeconds = 0f) {
            if (ReferenceEquals(_model.ShipViewAnchor, null))
                return;

            _model.ShipViewAnchor = null;
            string previousId = _model.CameraIdBeforeShipView;
            _model.CameraIdBeforeShipView = null;
            if (ActiveId == CameraIds.ShipCamera)
                BlendTo(string.IsNullOrEmpty(previousId) ? CameraIds.TPCamera : previousId, blendSeconds);
        }

        private void SpawnIdleCameras() {
            EnsureRoot();
            EnsureOutputCamera();
            EnsureBrain();
            DisableLoadedSceneCameras();
            SpawnCameras();
        }

        // The look pivot rides on the player (CameraLookRig): bring it back under the root so it goes down with it instead
        // of staying on the player next to the pivot the rebuilt cameras create.
        private void TearDownCameras() {
            ReturnLookPivotToRoot();
            if (_model.ShipViewPivot != null)
                UnityEngine.Object.Destroy(_model.ShipViewPivot.gameObject);

            if (_root != null)
                UnityEngine.Object.Destroy(_root.gameObject);

            _root = null;
            _output = null;
            _brain = null;
            _model.Clear();
        }

        private void SpawnCameras() {
            GameCamera fpPrefab = _catalog != null ? _catalog.FpCameraPrefab : null;
            GameCamera tpPrefab = _catalog != null ? _catalog.TpCameraPrefab : null;
            Spawn(CameraIds.FPCamera, fpPrefab);
            Spawn(CameraIds.TPCamera, tpPrefab);
            Spawn(CameraIds.ShipCamera, _catalog != null ? _catalog.ShipCameraPrefab : null);
        }

        private void Spawn(string id, GameCamera prefab) {
            if (_model.TryGet(id, out GameCamera existing) && existing != null)
                return;

            if (prefab == null) {
                Debug.LogError($"Camera: no {id} prefab in the camera catalog.");
                return;
            }

            GameCamera camera = UnityEngine.Object.Instantiate(prefab, _root);
            camera.name = id;
            // A camera with a screen shaker shows the screen shake (ScreenShakeModule: explosions).
            if (camera.TryGetComponent(out CameraShaker shaker))
                shaker.Bind(_screenShakeModel);

            Register(camera);
        }

        private void ApplyBinding(GameCamera camera) {
            if (camera == null)
                return;

            Transform target = _model.LookPivot != null ? _model.LookPivot : _model.Follow;
            if (camera.Kind == GameCameraKind.Ship)
                target = _model.ShipViewEye;

            camera.Bind(target, null);
            camera.LockFollowToTarget();
        }

        // The cameras' root from the catalog's prefab, with the output camera and its brain on it.
        private void EnsureRoot() {
            if (_root != null)
                return;

            GameObject prefab = _catalog != null ? _catalog.CameraRootPrefab : null;
            if (prefab == null) {
                Debug.LogError("Camera: no camera root prefab in the camera catalog.");
                return;
            }

            GameObject rootObject = UnityEngine.Object.Instantiate(prefab);
            UnityEngine.Object.DontDestroyOnLoad(rootObject);
            _root = rootObject.transform;
            _output = rootObject.GetComponentInChildren<Camera>(true);
            _brain = rootObject.GetComponentInChildren<CinemachineBrain>(true);
            EnsureLookPivot();
        }

        // A new look pivot from the catalog's prefab when there is none (it rides on the player and may go down with it).
        private void EnsureLookPivot() {
            if (_model.LookPivot != null || _root == null)
                return;

            CameraLookRig prefab = _catalog != null ? _catalog.LookPivotPrefab : null;
            if (prefab == null) {
                Debug.LogError("Camera: no look pivot prefab in the camera catalog.");
                return;
            }

            CameraLookRig pivot = UnityEngine.Object.Instantiate(prefab, _root);
            pivot.name = prefab.name;
            _model.LookPivot = pivot.transform;
        }

        private void EnsureShipViewPivot() {
            EnsureRoot();
            CameraLookRig prefab = _catalog != null ? _catalog.LookPivotPrefab : null;
            if (_model.ShipViewPivot != null || prefab == null)
                return;

            CameraLookRig pivot = UnityEngine.Object.Instantiate(prefab, _root);
            pivot.name = SHIP_VIEW_PIVOT_NAME;
            _model.ShipViewPivot = pivot.transform;
            _model.ShipViewEye = new GameObject(SHIP_VIEW_EYE_NAME).transform;
            _model.ShipViewEye.SetParent(pivot.transform, false);
            PlaceShipViewEye();
        }

        private void PlaceShipViewEye() =>
            _model.ShipViewEye.SetLocalPositionAndRotation(_model.ShipViewEyeOffset, Quaternion.identity);

        private void ReturnLookPivotToRoot() {
            Transform pivot = _model.LookPivot;
            if (pivot == null || _root == null)
                return;

            if (pivot.parent != _root)
                pivot.SetParent(_root, true);
        }

        // The output camera and its brain come with the root prefab.
        private void EnsureOutputCamera() =>
            EnsureRoot();

        private void EnsureBrain() =>
            EnsureRoot();

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
            DisableSceneCameras(scene);
            EnsureBrain();
        }

        private void DisableLoadedSceneCameras() {
            for (int i = 0; i < SceneManager.sceneCount; i++)
                DisableSceneCameras(SceneManager.GetSceneAt(i));
        }

        private void DisableSceneCameras(Scene scene) {
            if (scene.IsValid() == false || scene.isLoaded == false)
                return;

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++) {
                Camera[] cameras = roots[i].GetComponentsInChildren<Camera>(true);
                for (int j = 0; j < cameras.Length; j++)
                    DisableSceneCamera(cameras[j]);
            }
        }

        private void DisableSceneCamera(Camera camera) {
            if (camera == null || camera == _output)
                return;

            if (_root != null && camera.transform.IsChildOf(_root))
                return;

            camera.enabled = false;
            if (camera.CompareTag("MainCamera"))
                camera.tag = "Untagged";

            AudioListener listener = camera.GetComponent<AudioListener>();
            if (listener != null)
                listener.enabled = false;
        }

        private static void InstallPresentHook() {
            PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop();
            if (Contains(loop, typeof(GameCameraService)))
                return;

            if (TryInsertPresent(ref loop) == false)
                return;

            PlayerLoop.SetPlayerLoop(loop);
        }

        private static bool TryInsertPresent(ref PlayerLoopSystem loop) {
            PlayerLoopSystem[] systems = loop.subSystemList;
            if (systems == null)
                return false;

            for (int i = 0; i < systems.Length; i++) {
                if (systems[i].type != typeof(PostLateUpdate))
                    continue;

                PlayerLoopSystem[] sub = systems[i].subSystemList;
                int count = sub != null ? sub.Length : 0;
                PlayerLoopSystem[] next = new PlayerLoopSystem[count + 1];
                next[0] = new PlayerLoopSystem {
                    type = typeof(GameCameraService),
                    updateDelegate = PresentAfterSimulation
                };
                for (int n = 0; n < count; n++)
                    next[n + 1] = sub[n];

                systems[i].subSystemList = next;
                loop.subSystemList = systems;
                return true;
            }

            return false;
        }

        private static bool Contains(PlayerLoopSystem system, Type type) {
            if (system.type == type)
                return true;

            PlayerLoopSystem[] sub = system.subSystemList;
            if (sub == null)
                return false;

            for (int i = 0; i < sub.Length; i++) {
                if (Contains(sub[i], type))
                    return true;
            }

            return false;
        }

        // The hook stays in the editor's player loop after Play mode ends, and the editor runs that loop whenever it
        // updates (on focus): out of Play mode it must do nothing, or it spawns a new camera root into the open scene.
        private static void PresentAfterSimulation() {
            if (Application.isPlaying == false) {
                _presenting = null;
                return;
            }

            if (_presenting != null)
                _presenting.PresentNow();
        }

        private void PresentNow() {
            ApplyLookRig();
            LookApplied?.Invoke();
            EnsureBrain();
            if (_brain != null)
                _brain.ManualUpdate();

            ApplyCinematicCamera();
            // The free camera (FreeCameraSystem) wins over the brain's pose while it flies.
            if (_freeCameraModel.IsActive && _output != null)
                _output.transform.SetPositionAndRotation(_freeCameraModel.Position, _freeCameraModel.Rotation);

            CameraMoved?.Invoke();
            Action after = AfterPresent;
            if (after != null)
                after();
        }

        // The shot is laid over the brain's pose by its weight, with the shake the brain's cameras have now.
        private void ApplyCinematicCamera() {
            if (_cinematicCameraModel.IsActive == false || _output == null || _brain == null)
                return;

            CameraState state = _brain.State;
            Quaternion shotRotation = _cinematicCameraModel.Rotation;
            Vector3 shake = shotRotation * (Quaternion.Inverse(state.RawOrientation) * state.PositionCorrection);
            Transform output = _output.transform;
            float weight = _cinematicCameraModel.Weight;
            output.SetPositionAndRotation(
                Vector3.Lerp(output.position, _cinematicCameraModel.Position + shake, weight),
                Quaternion.Slerp(output.rotation, shotRotation * state.OrientationCorrection, weight));
            _output.fieldOfView = Mathf.Lerp(_output.fieldOfView, _cinematicCameraModel.FieldOfView, weight);
        }

        private void ApplyLookRig() {
            Transform pivot = _model.LookPivot;
            if (pivot == null)
                return;

            if (_lookRig == null || _lookRig.transform != pivot)
                _lookRig = pivot.GetComponent<CameraLookRig>();

            if (_lookRig != null)
                _lookRig.Apply(_viewMotion.Advance(_lookRig, Time.deltaTime));

            if (_model.ShipViewPivot == null || _model.ShipViewPivot.TryGetComponent(out CameraLookRig shipRig) == false)
                return;

            shipRig.Apply();
            PlaceShipViewEye();
        }
    }
}
