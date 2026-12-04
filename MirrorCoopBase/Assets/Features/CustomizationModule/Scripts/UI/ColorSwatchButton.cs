using System;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CustomizationModule.Scripts.UI {
    // One palette colour as a button; the mark shows while it is the current choice.
    public sealed class ColorSwatchButton : MonoBehaviour {
        [SerializeField] private Button _button;
        [SerializeField] private Image _fill;
        [SerializeField] private GameObject _selectedMark;

        private int _index;

        public event Action<int> OnClicked;

        private void OnEnable() =>
            _button.onClick.AddListener(InvokeClicked);

        private void OnDisable() =>
            _button.onClick.RemoveListener(InvokeClicked);

        public void SetIndex(int index) =>
            _index = index;

        public void Show(Color color) =>
            _fill.color = color;

        public void SetSelected(bool isSelected) =>
            _selectedMark.SetActive(isSelected);

        private void InvokeClicked() =>
            OnClicked?.Invoke(_index);
    }
}
