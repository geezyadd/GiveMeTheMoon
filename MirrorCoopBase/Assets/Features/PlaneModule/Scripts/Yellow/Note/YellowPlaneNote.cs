using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow.Note {
    // The note the yellow plane leaves on its first pass: an envelope that flies off the plane and hangs in space by the platform (this
    // object's place). It flies to a player who comes near and opens its picture (YellowPlaneNoteWindow). That is for each player alone:
    // the others still see it and take it themselves. Once read, it hangs open on the shop. Only the drop is synced.
    public sealed class YellowPlaneNote : NetworkBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("What is seen of it.")]
        [SerializeField] private Transform _look;
        [Tooltip("For the ropes, while it hangs.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The open note on the shop, for the player who has read it.")]
        [SerializeField] private Transform _hung;
        [SerializeField, Min(0.01f)] private float _hangSeconds = 0.35f;
        [Tooltip("The plane has passed once it was this near to the middle of the platform and flies away, metres.")]
        [SerializeField, Min(0f)] private float _passedWithin = 130f;
        [Tooltip("From the plane to its place, seconds.")]
        [SerializeField, Min(0.1f)] private float _flightSeconds = 5f;
        [SerializeField] private float _turnDegreesPerSecond = 40f;
        [Tooltip("The green ring marks it on the screen for a player this near, metres.")]
        [SerializeField, Min(0f)] private float _markedWithin = 60f;
        [Tooltip("It flies to the local player who comes this near, metres.")]
        [SerializeField, Min(0f)] private float _pullDistance = 8f;
        [SerializeField, Min(0.01f)] private float _pullSeconds = 0.4f;

        [SyncVar] private YellowPlaneNoteDrop _drop;

        private DiveWantedItemModel _wantedItem;
        private PlayerControlBlockModel _controlBlock;
        private YellowPlaneNoteWindowModel _window;
        private YellowPlanePassWatch _passWatch;
        private Vector3 _lookScale;
        private bool _isTaken;
        private Vector3 _takenFrom;
        private float _takenSeconds;
        private Vector3 _hungScale;
        private float _hungSeconds;

        [Inject]
        private void InjectDependencies(DiveWantedItemModel wantedItem, PlayerControlBlockModel controlBlock, YellowPlaneNoteWindowModel window) {
            _wantedItem = wantedItem;
            _controlBlock = controlBlock;
            _window = window;
        }

        private void Awake() {
            _passWatch = new YellowPlanePassWatch(_passedWithin);
            _lookScale = _look.localScale;
            _look.gameObject.SetActive(false);
            _collider.enabled = false;
            _hungScale = _hung.localScale;
            _hung.gameObject.SetActive(false);
        }

        private void OnDisable() =>
            _wantedItem?.Set(this, null);

        private void Update() {
            if (isServer && _drop.IsDropped == false)
                WatchPlane();

            if (_isTaken)
                FlyToPlayer();
            else if (_drop.IsDropped)
                Hang((float)(NetworkTime.time - _drop.Time));
        }

        private void WatchPlane() {
            if (_plane.IsIntro == false) {
                _passWatch.Reset();
                return;
            }

            Vector3 place = _plane.DrawnPosition;
            if (_passWatch.HasJustPassed(Vector3.Distance(place, _plane.transform.position)))
                _drop = new YellowPlaneNoteDrop { Time = NetworkTime.time, From = place };
        }

        private void Hang(float seconds) {
            _look.gameObject.SetActive(true);
            _look.position = YellowPlaneNoteMotion.PlaceAt(_drop.From, transform.position, seconds, _flightSeconds);
            _look.Rotate(0f, _turnDegreesPerSecond * Time.deltaTime, 0f, Space.World);
            bool isThere = seconds >= _flightSeconds;
            _collider.enabled = isThere;

            float? distance = DistanceToLocalPlayer();
            _wantedItem.Set(this, distance <= _markedWithin ? _look.position : null);
            if (isThere && distance <= _pullDistance)
                Take();
        }

        // Null while the local player cannot take anything: dead, or a window has the controls.
        private float? DistanceToLocalPlayer() {
            NetworkIdentity player = NetworkClient.localPlayer;
            if (player == null || _controlBlock.IsBlocked || player.TryGetComponent(out CharacterMovableBase movable) == false
                || (player.TryGetComponent(out PlayerLifeBody life) && life.LifeState == PlayerLifeState.Dead))
                return null;

            return Vector3.Distance(movable.DrivenBody.Position, _look.position);
        }

        private void Take() {
            _isTaken = true;
            _takenFrom = _look.position;
            _takenSeconds = 0f;
            _collider.enabled = false;
            _wantedItem.Set(this, null);
        }

        private void FlyToPlayer() {
            if (_look.gameObject.activeSelf == false) {
                HangOnShop();
                return;
            }

            _takenSeconds += Time.deltaTime;
            float way = _takenSeconds / _pullSeconds;
            NetworkIdentity player = NetworkClient.localPlayer;
            if (way >= 1f || player == null) {
                _look.gameObject.SetActive(false);
                _window.Open();
                return;
            }

            // Slow at first, then faster and faster.
            way *= way;
            _look.position = Vector3.Lerp(_takenFrom, player.GetComponent<CharacterMovableBase>().DrivenBody.Position + Vector3.up, way);
            _look.localScale = _lookScale * (1f - 0.7f * way);
        }

        // Read and closed, it pops up on the shop and stays there.
        private void HangOnShop() {
            if (_window.IsOpen || _hungSeconds >= _hangSeconds)
                return;

            _hungSeconds += Time.deltaTime;
            _hung.gameObject.SetActive(true);
            _hung.localScale = _hungScale * Mathf.SmoothStep(0f, 1f, _hungSeconds / _hangSeconds);
        }
    }
}
