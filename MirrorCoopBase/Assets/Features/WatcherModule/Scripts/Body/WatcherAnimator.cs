using System;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // Every peer plays its own copy's clips (nothing of the animation is synced): the loop by the synced activity and
    // the speed this peer sees the body move at in ship space (idle, walk, run; the battle idle while gnawing; stunned;
    // die), a hit for every new synced hit and an attack for every new synced bite, over the loop until it ends.
    public sealed class WatcherAnimator : MonoBehaviour {
        // How quickly the measured speed follows the body, 1/s (smooths the network's steps out).
        private const float SPEED_SMOOTHING = 8f;
        // A one-shot gives the loop back this share of its length before its end (the cross-fade covers the rest).
        private const float ONE_SHOT_SHARE = 0.85f;

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _body;
        [SerializeField] private WatcherStateSync _stateSync;
        [SerializeField] private WatcherHealth _health;
        [SerializeField] private WatcherClipBinding[] _clips = Array.Empty<WatcherClipBinding>();

        private IWatcherClipRule _watcherClipRule;
        private WatcherConfiguration _watcherConfiguration;
        private int[] _stateHashes;
        private float[] _lengths;
        private WatcherClip _loop;
        private bool _isDying;
        private int _seenHits;
        private int _seenBites;
        private float _oneShotUntil;
        private Vector3 _lastPosition;
        private float _speed;

        [Inject]
        private void InjectDependencies(IWatcherClipRule watcherClipRule, WatcherConfiguration watcherConfiguration) {
            _watcherClipRule = watcherClipRule;
            _watcherConfiguration = watcherConfiguration;
        }

        private void Awake() {
            int count = Enum.GetValues(typeof(WatcherClip)).Length;
            _stateHashes = new int[count];
            _lengths = new float[count];
            for (int i = 0; i < _clips.Length; i++) {
                int index = (int)_clips[i].Clip;
                _stateHashes[index] = Animator.StringToHash(_clips[i].Clip.ToString());
                _lengths[index] = _clips[i].Motion.length;
            }
        }

        private void Start() {
            _lastPosition = _body.localPosition;
            _seenHits = _health.HitCount;
            _seenBites = _stateSync.BiteCount;
        }

        private void Update() {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || _isDying)
                return;

            MeasureSpeed(deltaTime);
            if (_stateSync.Activity == WatcherActivity.Dead) {
                _isDying = true;
                CrossFade(WatcherClip.Die);
                return;
            }

            PlayNewOneShots();
            if (Time.time < _oneShotUntil)
                return;

            WatcherClip loop = _watcherClipRule.PickLoop(_stateSync.Activity, _speed, _loop, _watcherConfiguration.WalkClipSpeed, _watcherConfiguration.RunClipSpeed);
            if (loop != _loop)
                CrossFade(loop);
        }

        private void MeasureSpeed(float deltaTime) {
            Vector3 position = _body.localPosition;
            float speed = (position - _lastPosition).magnitude / deltaTime;
            _lastPosition = position;
            _speed = Mathf.Lerp(_speed, speed, 1f - Mathf.Exp(-SPEED_SMOOTHING * deltaTime));
        }

        private void PlayNewOneShots() {
            if (_health.HitCount != _seenHits) {
                _seenHits = _health.HitCount;
                PlayOneShot(WatcherClip.Hit);
                return;
            }

            if (_stateSync.BiteCount == _seenBites)
                return;

            _seenBites = _stateSync.BiteCount;
            PlayOneShot(_seenBites % 2 == 0 ? WatcherClip.Attack2 : WatcherClip.Attack1);
        }

        private void PlayOneShot(WatcherClip clip) {
            CrossFade(clip);
            _oneShotUntil = Time.time + _lengths[(int)clip] * ONE_SHOT_SHARE;
        }

        // The loop is forgotten on a one-shot, so the loop after it fades back in.
        private void CrossFade(WatcherClip clip) {
            _loop = clip;
            _animator.CrossFadeInFixedTime(_stateHashes[(int)clip], _watcherConfiguration.CrossFadeSeconds, 0, 0f);
        }
    }
}
