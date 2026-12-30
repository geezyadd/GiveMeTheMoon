using System;
using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.PlayerBodyModule {
    // Lights the whole player model up for a moment like an emission, whatever its materials are: each skin is drawn
    // once more over itself, adding the flash colour. The model's own materials and their tints are not touched.
    public sealed class PlayerBodyFlash : MonoBehaviour, IBodyFlash {
        private static readonly int COLOR = Shader.PropertyToID("_Color");

        [SerializeField] private SkinnedMeshRenderer[] _skins = Array.Empty<SkinnedMeshRenderer>();
        [Tooltip("The BodyFlash shader: adds its colour over what is drawn.")]
        [SerializeField] private Material _material;

        private SkinnedMeshRenderer[] _overlays;
        private MaterialPropertyBlock _block;
        private Color _color;
        private float _seconds;
        private float _left;

        public void Flash(Color color, float seconds) {
            _overlays ??= Array.ConvertAll(_skins, CreateOverlay);
            _block ??= new MaterialPropertyBlock();
            _color = color;
            _seconds = Mathf.Max(seconds, 0.01f);
            _left = _seconds;
            Show();
        }

        private void LateUpdate() {
            if (_left <= 0f)
                return;

            _left -= Time.deltaTime;
            Show();
        }

        private void OnDisable() {
            _left = 0f;
            if (_overlays != null)
                Show();
        }

        private void Show() {
            float share = Mathf.Clamp01(_left / Mathf.Max(_seconds, 0.01f));
            // Set as a vector: SetColor would convert the HDR colour from gamma once more.
            _block.SetVector(COLOR, _color * (share * share));
            for (int i = 0; i < _overlays.Length; i++) {
                SkinnedMeshRenderer overlay = _overlays[i];
                SkinnedMeshRenderer skin = _skins[i];
                if (overlay == null || skin == null)
                    continue;

                // A hidden body (a dead player, the own head in first person) does not flash.
                overlay.enabled = share > 0f && skin.enabled && skin.shadowCastingMode != ShadowCastingMode.ShadowsOnly;
                if (overlay.enabled == false)
                    continue;

                overlay.SetPropertyBlock(_block);
                for (int shape = 0; shape < skin.sharedMesh.blendShapeCount; shape++)
                    overlay.SetBlendShapeWeight(shape, skin.GetBlendShapeWeight(shape));
            }
        }

        private SkinnedMeshRenderer CreateOverlay(SkinnedMeshRenderer skin) {
            var overlayObject = new GameObject(skin.name + " Flash") { layer = skin.gameObject.layer };
            overlayObject.transform.SetParent(skin.transform, false);
            var overlay = overlayObject.AddComponent<SkinnedMeshRenderer>();
            overlay.sharedMesh = skin.sharedMesh;
            overlay.bones = skin.bones;
            overlay.rootBone = skin.rootBone;
            overlay.updateWhenOffscreen = true;
            var materials = new Material[skin.sharedMesh.subMeshCount];
            Array.Fill(materials, _material);
            overlay.sharedMaterials = materials;
            overlay.shadowCastingMode = ShadowCastingMode.Off;
            overlay.receiveShadows = false;
            overlay.enabled = false;
            return overlay;
        }
    }
}
