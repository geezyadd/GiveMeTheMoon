using System;
using Features.MvpModule;
using UnityEngine;
using UnityEngine.UI;

namespace Features.MenuModule.Scripts {
    public abstract class MenuExitViewBase : ViewBehaviour {
        public Action OnExitClicked;
    }

    // The main menu's Exit button.
    public sealed class MenuExitView : MenuExitViewBase {
        [SerializeField] private Button _button;

        protected override void OnEnable() {
            base.OnEnable();
            _button.onClick.AddListener(OnClicked);
        }

        protected override void OnDisable() {
            _button.onClick.RemoveListener(OnClicked);
            base.OnDisable();
        }

        private void OnClicked() =>
            OnExitClicked?.Invoke();
    }
}
