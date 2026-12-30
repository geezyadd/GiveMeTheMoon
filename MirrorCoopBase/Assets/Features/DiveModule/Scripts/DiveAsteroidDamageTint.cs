using System;
using Features.DiveModule.Pooling;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // Darkens an asteroid's rock as it takes damage: multiplies the material's own base colour by the tint, through a
    // property block, so the shared material is never changed. A rock in its own colour has no block, and rocks that all
    // wear another colour share a copy of the material (DiveRockMaterials says why).
    public sealed class DiveAsteroidDamageTint : MonoBehaviour, IDiveRockPart {
        private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer _renderer;
        [Tooltip("The simple models the rock is seen by from far away: they take the same colour.")]
        [SerializeField] private Renderer[] _farRenderers = Array.Empty<Renderer>();

        [Tooltip("What the broken rock's pieces wear; empty: the rock's own material.")]
        [SerializeField] private Material _pieceMaterial;

        [Tooltip("On: never the anchor rocks' grey (a prop has colours of its own).")]
        [SerializeField] private bool _keepsColours;

        private DiveRockMaterials _materials;
        private MaterialPropertyBlock _block;
        private Material _material;
        private Material[] _farMaterials;
        private Color _baseColor = Color.white;

        // The rock's renderer (its bounds and material show the break).
        public Renderer Renderer => _renderer;
        public Material PieceMaterial => _pieceMaterial != null ? _pieceMaterial : _material;

        [Inject]
        private void InjectDependencies(DiveRockMaterials materials) =>
            _materials = materials;

        private void Awake() {
            _block = new MaterialPropertyBlock();
            _material = _renderer.sharedMaterial;
            _farMaterials = Array.ConvertAll(_farRenderers, farRenderer => farRenderer.sharedMaterial);
            if (_material != null && _material.HasProperty(BASE_COLOR))
                _baseColor = _material.GetColor(BASE_COLOR);
        }

        public void ResetToNew() {
            PutBack(_renderer, _material);
            for (int i = 0; i < _farRenderers.Length; i++)
                PutBack(_farRenderers[i], _farMaterials[i]);
        }

        private static void PutBack(Renderer target, Material material) {
            target.SetPropertyBlock(null);
            target.sharedMaterial = material;
        }

        public void Show(Color tint) {
            if (_block == null)
                Awake();

            Show(_renderer, tint);
            foreach (Renderer farRenderer in _farRenderers)
                Show(farRenderer, tint);
        }

        private void Show(Renderer target, Color tint) {
            target.GetPropertyBlock(_block);
            if (tint == Color.white && _block.HasColor(BASE_COLOR) == false)
                return;

            _block.SetColor(BASE_COLOR, _baseColor * tint);
            target.SetPropertyBlock(_block);
        }

        public bool IsTinted(Renderer renderer) =>
            _keepsColours == false && (renderer == _renderer || Array.IndexOf(_farRenderers, renderer) >= 0);

        public static Material Replaced(Material source, Color color, DiveRockMaterials materials) =>
            materials.With(source, BASE_COLOR, color);

        // Puts this colour in place of the material's own (an anchor rock's grey).
        public void Replace(Color color) {
            if (_keepsColours)
                return;

            if (_block == null)
                Awake();

            _renderer.sharedMaterial = Replaced(_material, color, _materials);
            foreach (Renderer farRenderer in _farRenderers)
                farRenderer.sharedMaterial = _renderer.sharedMaterial;
        }
    }
}
