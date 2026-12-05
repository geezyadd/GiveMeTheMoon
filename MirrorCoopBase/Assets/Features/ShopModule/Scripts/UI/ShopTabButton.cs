using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // A tab button of the shop window: the title and the mark of the open tab.
    public sealed class ShopTabButton : MonoBehaviour {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private GameObject _selectedMark;

        private int _index;

        public event Action<int> OnClicked;

        public string Title => _title.text;

        private void Awake() =>
            _button.onClick.AddListener(OnButtonClicked);

        private void OnDestroy() =>
            _button.onClick.RemoveListener(OnButtonClicked);

        public void Bind(int index, string title) {
            _index = index;
            _title.text = title;
        }

        public void SetSelected(bool isSelected) =>
            _selectedMark.SetActive(isSelected);

        private void OnButtonClicked() =>
            OnClicked?.Invoke(_index);
    }
}
