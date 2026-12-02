using Features.PoiDanceModule.Core;
using TMPro;
using UnityEngine;

namespace Features.PoiDanceModule {
    // Every peer: a sign over the start button: how many live players are on the floor while not everyone is, what to
    // press when everyone is, and what happens during the dance.
    public sealed class PoiDanceHintView : MonoBehaviour {
        private const string PLAYERS_FORMAT = "{0}/{1} players";
        private const string READY_TEXT = "Press E to dance";
        private const string ROUND_TEXT = "Dance like him!";
        private const string FAILED_TEXT = "Again!";
        private const string CHORUS_TEXT = "Encore!";

        [SerializeField] private PoiDanceFloor _floor;
        [SerializeField] private TMP_Text _text;

        private void OnEnable() {
            _floor.OnShownChanged += OnShownChanged;
            Show();
        }

        private void OnDisable() =>
            _floor.OnShownChanged -= OnShownChanged;

        private void Show() =>
            _text.text = Describe();

        private string Describe() {
            switch (_floor.Phase) {
                case PoiDancePhase.Waiting:
                    return _floor.CanStart ? READY_TEXT : string.Format(PLAYERS_FORMAT, _floor.AliveOnFloor, _floor.Alive);
                case PoiDancePhase.Round:
                case PoiDancePhase.Passed:
                    return ROUND_TEXT;
                case PoiDancePhase.Failed:
                    return FAILED_TEXT;
                case PoiDancePhase.Chorus:
                    return CHORUS_TEXT;
                default:
                    return string.Empty;
            }
        }

        private void OnShownChanged() =>
            Show();
    }
}
