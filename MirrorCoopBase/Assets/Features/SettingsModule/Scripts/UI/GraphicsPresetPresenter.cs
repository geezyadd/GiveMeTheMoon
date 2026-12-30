using System.Collections.Generic;
using Features.MvpModule;
using Features.SettingsModule.Video;

namespace Features.SettingsModule.UI {
    // Shows the preset the draft's settings match, or "Custom" when they match none, and writes the next preset's values
    // into the draft. From Custom, next is the first preset and previous the last one.
    public sealed class GraphicsPresetPresenter : PresenterBehaviour<GraphicsPresetViewBase> {
        private const string CUSTOM_LABEL = "Custom";

        private readonly SettingsDraftModel _draft;
        private readonly IReadOnlyList<GraphicsPreset> _presets;

        public GraphicsPresetPresenter(SettingsDraftModel draft, VideoSettingsConfiguration configuration) {
            _draft = draft;
            _presets = configuration.GraphicsPresets;
        }

        protected override void OnViewSet() {
            View.OnPreviousClicked += OnPreviousClicked;
            View.OnNextClicked += OnNextClicked;
            _draft.Values.OnValueChanged += OnDraftValueChanged;
            Refresh();
        }

        protected override void OnDisposed() {
            View.OnPreviousClicked -= OnPreviousClicked;
            View.OnNextClicked -= OnNextClicked;
            _draft.Values.OnValueChanged -= OnDraftValueChanged;
        }

        private void OnPreviousClicked() =>
            Step(-1);

        private void OnNextClicked() =>
            Step(1);

        private void Step(int direction) {
            if (_presets.Count == 0)
                return;

            int index = FindMatchingIndex();
            int next = index >= 0 ? (index + direction + _presets.Count) % _presets.Count
                : direction > 0 ? 0
                : _presets.Count - 1;
            _presets[next].WriteTo(_draft.Values);
        }

        private void OnDraftValueChanged(string key) =>
            Refresh();

        private void Refresh() {
            int index = FindMatchingIndex();
            View.SetValueText(index >= 0 ? _presets[index].Label : CUSTOM_LABEL);
        }

        private int FindMatchingIndex() {
            for (int index = 0; index < _presets.Count; index++)
                if (_presets[index].Matches(_draft.Values))
                    return index;

            return -1;
        }
    }
}
