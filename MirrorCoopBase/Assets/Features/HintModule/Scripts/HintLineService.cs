using System.Collections.Generic;
using Features.HintModule.Contracts;

namespace Features.HintModule {
    public sealed class HintLineService : IHintLineService {
        private const string CLICK_LABEL = "CLICK";
        private const string HOLD_LABEL = "HOLD";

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

        public IReadOnlyList<HintLine> Build(IReadOnlyList<HintType> guide, InteractionHint hovered, bool isUsable, InteractionHint held) {
            _selectedHints.Clear();
            if (hovered != null && TrySelectByState(hovered) == false)
                _selectedHints.AddRange(hovered.Select(isUsable));

            _selectedHints.InsertRange(0, guide);

            if (held != null)
                AddMissing(held.HeldHints);

            _lines.Clear();
            foreach (HintType type in _selectedHints)
                _lines.Add(Build(type));

            return _lines;
        }

        public HintLine Build(HintType hint) {
            HintDefinition definition = _hintCatalog.Get(hint);
            string key = _hintKeyLabelService.GetLabel(definition.Input);
            return new HintLine(definition.Text, definition.Press switch {
                HintPress.Click => $"{CLICK_LABEL} {key}",
                HintPress.Hold => $"{HOLD_LABEL} {key}",
                _ => key
            }, definition.Spot);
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
