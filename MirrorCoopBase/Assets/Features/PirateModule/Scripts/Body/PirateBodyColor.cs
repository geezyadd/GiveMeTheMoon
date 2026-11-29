using Features.PirateModule.Configuration;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // Paints the pirate's body in the pirate colour from the configuration, on every peer, through a property block so
    // the shared player material stays untouched.
    public sealed class PirateBodyColor : MonoBehaviour {
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer _body;

        private PirateConfiguration _pirateConfiguration;

        [Inject]
        private void InjectDependencies(PirateConfiguration pirateConfiguration) =>
            _pirateConfiguration = pirateConfiguration;

        private void Start() {
            MaterialPropertyBlock block = new();
            _body.GetPropertyBlock(block);
            block.SetColor(_baseColorId, _pirateConfiguration.BodyColor);
            _body.SetPropertyBlock(block);
        }
    }
}
