using TMPro;
using UnityEngine;

namespace Features.PoiFakeCardsModule {
    // Every peer: a sign over the plates that says who found the real card, once it is found.
    public sealed class PoiFakeCardsFinderView : MonoBehaviour {
        private const string FOUND_FORMAT = "Card found by {0}";

        [SerializeField] private PoiFakeCards _riddle;
        [SerializeField] private TMP_Text _text;

        private string _shownName;

        private void LateUpdate() {
            string finderName = _riddle.IsSolved ? _riddle.FinderName : null;
            if (finderName == _shownName)
                return;

            _shownName = finderName;
            _text.text = finderName != null ? string.Format(FOUND_FORMAT, finderName) : string.Empty;
        }
    }
}
