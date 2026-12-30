using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // The moat's water: whoever falls in splashes and a moment later stands at the level's start again. So does whoever
    // leaves the level over its outer edge, without a splash.
    public sealed class DioramaWater : NetworkBehaviour {
        [Tooltip("In the level's axes, metres.")]
        [SerializeField] private float _height = -1f;
        [Tooltip("A body this much above the water is in it: the body's position is its middle.")]
        [SerializeField] private float _bodyMiddle = 0.4f;
        [Tooltip("Players farther than this from the level's middle are not in it, metres.")]
        [SerializeField, Min(1f)] private float _levelRadius = 40f;
        [Tooltip("Half the size a player may be in, along the level and across it, metres.")]
        [SerializeField] private Vector2 _halfSize = new(13.5f, 5f);
        [SerializeField, Min(0f)] private float _returnSeconds = 0.55f;
        [SerializeField] private Transform _start;
        [SerializeField] private Renderer _surface;
        [SerializeField] private ParticleSystem _bodySplash;
        [SerializeField] private ParticleSystem _bigSplash;

        private static readonly int STANDING = Shader.PropertyToID("_Standing");

        private readonly Dictionary<NetworkIdentity, float> _returnTimes = new();
        private readonly List<NetworkIdentity> _returned = new();
        private MaterialPropertyBlock _surfaceBlock;

        public float Height => _height;

        private void Update() {
            if (isServer == false)
                return;

            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null)
                    ServerCheck(connection.identity);

            ServerReturnFallen();
        }

        public bool IsInLevel(NetworkIdentity player) {
            Vector3 local = transform.InverseTransformPoint(player.transform.position);
            return new Vector2(local.x, local.z).sqrMagnitude <= _levelRadius * _levelRadius;
        }

        // To the level's start in a moment. False when they are on their way already.
        [Server]
        public bool ServerReturn(NetworkIdentity player) =>
            _returnTimes.TryAdd(player, Time.time + _returnSeconds);

        public void ShowBigSplash(Vector3 local) =>
            Play(_bigSplash, local);

        // Foam around what stands in the water: its middle and half its size, in the level's axes.
        public void ShowStanding(Vector2 middle, Vector2 halfSize) =>
            SetStanding(new Vector4(middle.x, middle.y, halfSize.x, halfSize.y));

        public void HideStanding() =>
            SetStanding(Vector4.zero);

        private void SetStanding(Vector4 standing) {
            _surfaceBlock ??= new MaterialPropertyBlock();
            _surfaceBlock.SetVector(STANDING, standing);
            _surface.SetPropertyBlock(_surfaceBlock);
        }

        private void ServerCheck(NetworkIdentity player) {
            Vector3 local = transform.InverseTransformPoint(player.transform.position);
            bool isOut = Mathf.Abs(local.x) > _halfSize.x || Mathf.Abs(local.z) > _halfSize.y;
            bool isInWater = isOut == false && local.y <= _height + _bodyMiddle;
            if (IsInLevel(player) == false || (isOut || isInWater) == false || ServerReturn(player) == false)
                return;

            if (isInWater)
                RpcSplash(new Vector3(local.x, _height, local.z));
        }

        private void ServerReturnFallen() {
            _returned.Clear();
            foreach (KeyValuePair<NetworkIdentity, float> fallen in _returnTimes)
                if (fallen.Key == null || Time.time >= fallen.Value)
                    _returned.Add(fallen.Key);

            foreach (NetworkIdentity player in _returned) {
                _returnTimes.Remove(player);
                if (player != null)
                    DioramaPlacement.ServerPlace(player, _start);
            }
        }

        [ClientRpc]
        private void RpcSplash(Vector3 local) =>
            Play(_bodySplash, local);

        private void Play(ParticleSystem splash, Vector3 local) {
            splash.transform.position = transform.TransformPoint(local);
            splash.Play(true);
        }
    }
}
