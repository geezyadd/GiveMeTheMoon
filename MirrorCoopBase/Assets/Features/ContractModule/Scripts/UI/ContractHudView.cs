using UnityEngine;
using UnityEngine.UI;

namespace Features.ContractModule.Scripts.UI {
    public sealed class ContractHudView : ContractHudViewBase {
        [SerializeField] private GameObject _progressPanel;
        [SerializeField] private Text _progressLabel;
        [SerializeField] private GameObject _announcementPanel;
        [SerializeField] private Text _announcementLabel;
        [Tooltip("How long a message stays on the screen, s.")]
        [SerializeField, Min(0.1f)] private float _announcementSeconds = 6f;

        private float _announcementLeft;

        public override void SetProgress(string progress) {
            bool hasProgress = string.IsNullOrEmpty(progress) == false;
            _progressPanel.SetActive(hasProgress);
            _progressLabel.text = progress;
        }

        public override void ShowAnnouncement(string message) {
            _announcementLabel.text = message;
            _announcementPanel.SetActive(true);
            _announcementLeft = _announcementSeconds;
        }

        private void Update() {
            if (_announcementLeft <= 0f)
                return;

            _announcementLeft -= Time.unscaledDeltaTime;
            if (_announcementLeft <= 0f)
                _announcementPanel.SetActive(false);
        }
    }
}
