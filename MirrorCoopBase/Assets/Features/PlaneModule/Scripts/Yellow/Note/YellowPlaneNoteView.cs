using UnityEngine;
using UnityEngine.UI;

namespace Features.PlaneModule.Yellow.Note {
    // The picture pops up on a dimmed screen; a click anywhere or on the cross closes it.
    public sealed class YellowPlaneNoteView : YellowPlaneNoteViewBase {
        [SerializeField] private RectTransform _paper;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Button[] _closeButtons;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _popFromScale = 0.6f;
        [Tooltip("It turns this much while it pops up, degrees.")]
        [SerializeField] private float _popTurn = 10f;

        private Quaternion _restTurn;
        private float _shownSeconds;

        protected override void OnEnable() {
            base.OnEnable();
            _restTurn = _paper.localRotation;
            _shownSeconds = 0f;
            Pop(0f);
            foreach (Button button in _closeButtons)
                button.onClick.AddListener(InvokeCloseClicked);
        }

        protected override void OnDisable() {
            foreach (Button button in _closeButtons)
                button.onClick.RemoveListener(InvokeCloseClicked);
            _paper.localRotation = _restTurn;
            base.OnDisable();
        }

        private void Update() {
            if (_shownSeconds >= _popSeconds)
                return;

            _shownSeconds += Time.unscaledDeltaTime;
            Pop(Mathf.Clamp01(_shownSeconds / _popSeconds));
        }

        private void Pop(float share) {
            float left = (1f - share) * (1f - share);
            _group.alpha = 1f - left;
            _paper.localScale = Vector3.one * Mathf.Lerp(1f, _popFromScale, left);
            _paper.localRotation = _restTurn * Quaternion.Euler(0f, 0f, _popTurn * left);
        }
    }
}
