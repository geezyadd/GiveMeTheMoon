using System;
using System.Collections.Generic;
using Features.ShopModule.Scripts.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // One node of a shop tree: a small tile in its branch's colour. Bought it is filled, open it has a bright rim that
    // glows while the crew can pay for it, locked it is dark. It grows under the pointer and jumps when bought.
    public sealed class ShopTreeNodeView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler,
        IDeselectHandler {
        [SerializeField] private Button _button;
        [Tooltip("What grows and jumps; the button itself keeps its size.")]
        [SerializeField] private RectTransform _tile;
        [SerializeField] private Image _glow;
        [SerializeField] private Image _fill;
        [SerializeField] private Image _border;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _pipTemplate;
        [Header("Colours")]
        [SerializeField] private Color _darkFill = Color.black;
        [SerializeField] private Color _lockedTint = Color.gray;
        [SerializeField] private Color _boughtIconTint = Color.white;
        [Tooltip("How much of the branch's colour an open tile's fill takes.")]
        [SerializeField, Range(0f, 1f)] private float _openFillShare = 0.18f;
        [Tooltip("...and a bought one's.")]
        [SerializeField, Range(0f, 1f)] private float _boughtFillShare = 0.75f;
        [Tooltip("How bright an open tile is while the crew cannot pay for it.")]
        [SerializeField, Range(0f, 1f)] private float _poorShare = 0.6f;
        [Header("Motion")]
        [SerializeField, Min(1f)] private float _hoverScale = 1.15f;
        [SerializeField, Min(0.01f)] private float _scaleSeconds = 0.06f;
        [SerializeField, Min(0f)] private float _buyJump = 0.45f;
        [SerializeField, Min(0.01f)] private float _buyJumpSeconds = 0.35f;
        [Tooltip("The glow of a tile that can be bought, weakest and strongest, and its swings a second.")]
        [SerializeField] private Vector2 _glowAlpha = new(0.25f, 0.7f);
        [SerializeField, Min(0f)] private float _glowSpeed = 0.6f;
        [Tooltip("A new tile (a new tier opened it, not looked at yet) beats this much bigger, a share of its size, " +
            "this many times a second, its glow full.")]
        [SerializeField, Min(0f)] private float _newBeat = 0.12f;
        [SerializeField, Min(0f)] private float _newBeatSpeed = 1.6f;

        private readonly List<Image> _pips = new();
        private int _index;
        private bool _isBound;
        private bool _isPointed;
        private bool _isGlowing;
        private bool _isNew;
        private ShopTreeNodeState _state;
        private float _scale = 1f;
        private float _jumpLeft;

        public event Action<int> OnClicked;
        public event Action<int> OnPointed;

        private void Awake() =>
            _button.onClick.AddListener(OnButtonClicked);

        private void OnDestroy() =>
            _button.onClick.RemoveListener(OnButtonClicked);

        private void OnDisable() {
            _isPointed = false;
            _jumpLeft = 0f;
        }

        private void Update() {
            float target = _isPointed ? _hoverScale : 1f;
            _scale = Mathf.Lerp(_scale, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime / _scaleSeconds));
            _jumpLeft = Mathf.Max(0f, _jumpLeft - Time.unscaledDeltaTime / _buyJumpSeconds);
            float beat = _isNew ? _newBeat * Mathf.Abs(Mathf.Sin(Time.unscaledTime * _newBeatSpeed * Mathf.PI)) : 0f;
            _tile.localScale = Vector3.one * (_scale + beat + _buyJump * Mathf.Sin(_jumpLeft * Mathf.PI) * _jumpLeft);
            if (_isNew) {
                SetAlpha(_glow, _glowAlpha.y);
                return;
            }

            if (_isGlowing == false)
                return;

            float swing = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _glowSpeed * 2f * Mathf.PI);
            SetAlpha(_glow, Mathf.Lerp(_glowAlpha.x, _glowAlpha.y, swing));
        }

        public void SetIndex(int index) =>
            _index = index;

        public void Bind(ShopTreeNodeDisplay display) {
            gameObject.SetActive(display.State != ShopTreeNodeState.Hidden);
            _isNew = display.IsNew;
            bool isBought = display.State == ShopTreeNodeState.Bought;
            bool isLocked = display.State == ShopTreeNodeState.Locked;
            if (_isBound && isBought && _state != ShopTreeNodeState.Bought)
                _jumpLeft = 1f;

            _isBound = true;
            _state = display.State;
            Color accent = isLocked ? _lockedTint : display.Accent;
            if (display.State == ShopTreeNodeState.Open && display.IsAffordable == false)
                accent = Color.Lerp(_darkFill, accent, _poorShare);

            float fillShare = isBought ? _boughtFillShare : isLocked ? 0f : _openFillShare;
            _fill.color = Color.Lerp(_darkFill, accent, fillShare);
            _border.color = accent;
            _icon.sprite = display.Icon;
            _icon.color = isBought ? _boughtIconTint : accent;
            _glow.color = accent;
            _isGlowing = display.State == ShopTreeNodeState.Open && display.IsAffordable;
            SetAlpha(_glow, 0f);
            SetPips(display.Pips, _icon.color);
            _button.interactable = display.IsBuyable;
        }

        public void OnPointerEnter(PointerEventData eventData) =>
            Point();

        public void OnPointerExit(PointerEventData eventData) =>
            _isPointed = false;

        public void OnSelect(BaseEventData eventData) =>
            Point();

        public void OnDeselect(BaseEventData eventData) =>
            _isPointed = false;

        private void Point() {
            _isPointed = true;
            OnPointed?.Invoke(_index);
        }

        private void SetPips(int count, Color color) {
            _pipTemplate.gameObject.SetActive(false);
            while (_pips.Count < count)
                _pips.Add(Instantiate(_pipTemplate, _pipTemplate.transform.parent));

            for (int i = 0; i < _pips.Count; i++) {
                _pips[i].gameObject.SetActive(i < count);
                _pips[i].color = color;
            }
        }

        private static void SetAlpha(Graphic graphic, float alpha) {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }

        private void OnButtonClicked() =>
            OnClicked?.Invoke(_index);
    }
}
