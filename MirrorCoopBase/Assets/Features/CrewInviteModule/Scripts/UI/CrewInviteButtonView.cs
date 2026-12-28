using System;
using Features.MvpModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CrewInviteModule.Scripts.UI {
    public abstract class CrewInviteButtonViewBase : ViewBehaviour {
        public Action OnInviteClicked;

        public abstract void Show(string text, bool canInvite);
    }

    // The pause menu's button that invites a Steam friend.
    public sealed class CrewInviteButtonView : CrewInviteButtonViewBase {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;

        protected override void OnEnable() {
            base.OnEnable();
            _button.onClick.AddListener(OnClicked);
        }

        protected override void OnDisable() {
            _button.onClick.RemoveListener(OnClicked);
            base.OnDisable();
        }

        public override void Show(string text, bool canInvite) {
            _label.text = text;
            _button.interactable = canInvite;
        }

        private void OnClicked() =>
            OnInviteClicked?.Invoke();
    }
}
