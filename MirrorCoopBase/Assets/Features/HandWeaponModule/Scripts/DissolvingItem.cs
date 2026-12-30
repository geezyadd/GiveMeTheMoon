using System.Collections;
using Features.VfxModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.HandWeaponModule.Scripts {
    // An item that can dissolve: it hangs where it is, cannot be taken any more, shrinks away in sparks on every peer and
    // is removed.
    public sealed class DissolvingItem : NetworkBehaviour {
        [SerializeField] private Rigidbody _body;
        [Tooltip("What shrinks: the model.")]
        [SerializeField] private Transform _view;
        [SerializeField, Min(0.05f)] private float _seconds = 0.5f;
        [Tooltip("Played where the item is as it begins to dissolve; empty: none.")]
        [SerializeField] private VfxDefinition _effect;
        [SerializeField, Min(0f)] private float _effectScale = 1f;

        private IVfxService _vfx;
        private bool _isDissolving;

        [Inject]
        private void InjectDependencies(IVfxService vfx) =>
            _vfx = vfx;

        [Server]
        public void ServerDissolve() {
            if (_isDissolving)
                return;

            _body.isKinematic = true;
            RpcDissolve();
            if (isClient == false)
                Dissolve();
            StartCoroutine(RemoveWhenGone());
        }

        [ClientRpc]
        private void RpcDissolve() =>
            Dissolve();

        private void Dissolve() {
            if (_isDissolving)
                return;

            _isDissolving = true;
            foreach (Collider solid in GetComponentsInChildren<Collider>(true))
                solid.enabled = false;
            if (_effect != null && _vfx != null)
                _vfx.Play(_effect, _view.position, Quaternion.identity, _effectScale);
            StartCoroutine(Shrink());
        }

        private IEnumerator Shrink() {
            Vector3 full = _view.localScale;
            for (float passed = 0f; passed < _seconds; passed += Time.deltaTime) {
                float share = passed / _seconds;
                _view.localScale = full * (1f - share * share);
                yield return null;
            }

            _view.localScale = Vector3.zero;
        }

        private IEnumerator RemoveWhenGone() {
            yield return new WaitForSeconds(_seconds);
            NetworkServer.Destroy(gameObject);
        }
    }
}
