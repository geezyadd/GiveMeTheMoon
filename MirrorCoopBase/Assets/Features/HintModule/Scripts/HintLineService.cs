using System.Collections.Generic;
using Features.HintModule.Contracts;

namespace Features.HintModule {
    public sealed class HintLineService : IHintLineService {
        private readonly HintCatalog _hintCatalog;
        private readonly IHintKeyLabelService _hintKeyLabelService;
        private readonly List<IHintStateProvider> _hintStateProviders;
        private readonly List<HintType> _selectedHints = new();
        private readonly List<HintLine> _lines = new();

        public HintLineService(
            HintCatalog hintCatalog,
            IHintKeyLabelService hintKeyLabelService,
            List<IHintStateProvider> hintStateProviders) {
            _hintCatalog = hintCatalog;
            _hintKeyLabelService = hintKeyLabelService;
            _hintStateProviders = hintStateProviders;
        }

        public IReadOnlyList<HintLine> Build(InteractionHint hovered, bool isUsable, InteractionHint held) {
            _selectedHints.Clear();
            if (hovered != null && TrySelectByState(hovered) == false)
                _selectedHints.AddRange(hovered.Select(isUsable));

            if (held != null)
                AddMissing(held.HeldHints);

            _lines.Clear();
            foreach (HintType type in _selectedHints) {
                HintDefinition definition = _hintCatalog.Get(type);
                _lines.Add(new HintLine(definition.Text, _hintKeyLabelService.GetLabel(definition.Input)));
            }

            return _lines;
        }

        private void AddMissing(IReadOnlyList<HintType> hints) {
            foreach (HintType hint in hints) {
                if (_selectedHints.Contains(hint) == false)
                    _selectedHints.Add(hint);
            }
        }

        private bool TrySelectByState(InteractionHint hint) {
            foreach (IHintStateProvider provider in _hintStateProviders) {
                if (provider.TrySelect(hint, _selectedHints))
                    return true;
            }

            return false;
        }
    }
}
