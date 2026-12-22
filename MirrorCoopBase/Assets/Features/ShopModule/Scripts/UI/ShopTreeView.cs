using System.Collections.Generic;
using Features.ShopModule.Scripts.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ShopModule.Scripts.UI {
    // The shop window's tree tab: the nodes in their cells, a line from every node to the ones it opens, and beside them
    // what the node under the pointer is (until then, the first one that can be bought next). The tree is centred in its
    // area and shrinks to fit when it has outgrown it.
    public sealed class ShopTreeView : ShopTreeViewBase {
        [SerializeField] private ShopTreeNodeView _nodeTemplate;
        [SerializeField] private Image _lineTemplate;
        [Tooltip("The space the tree may take.")]
        [SerializeField] private RectTransform _area;
        [Tooltip("The tree itself, the parent of the lines and the nodes; moved and scaled to fit the area.")]
        [SerializeField] private RectTransform _tree;
        [Tooltip("Stands under the nodes' parent, so the lines are drawn behind them.")]
        [SerializeField] private RectTransform _lineParent;
        [SerializeField] private RectTransform _nodeParent;
        [SerializeField] private ShopTreeDetails _details;
        [Tooltip("From one cell's node to the next one's, right and down, canvas units.")]
        [SerializeField] private Vector2 _cellSize = new(124f, 124f);
        [SerializeField, Min(1f)] private float _lineWidth = 5f;
        [SerializeField] private Color _lockedLineColor = Color.gray;
        [Tooltip("How much of the branch's colour the line to a node that is open but not bought has.")]
        [SerializeField, Range(0f, 1f)] private float _openLineShare = 0.55f;
        [Tooltip("After a purchase further clicks are ignored this long, seconds: a double click must not buy the next " +
            "level before the first one has come back from the server.")]
        [SerializeField, Min(0f)] private float _clickPauseSeconds = 0.4f;

        private readonly List<ShopTreeNodeView> _nodes = new();
        private readonly List<Image> _lines = new();
        private readonly List<int> _lineTargets = new();
        private readonly List<int> _lineSources = new();
        private IReadOnlyList<ShopTreeNodeDisplay> _displays;
        private int _pointed = -1;
        private float _nextClickTime;

        public override void DisposeView() {
            Clear();
            base.DisposeView();
        }

        public override void SetPlaces(IReadOnlyList<ShopTreeNodePlace> places) {
            Clear();
            _nodeTemplate.gameObject.SetActive(false);
            _lineTemplate.gameObject.SetActive(false);
            for (int i = 0; i < places.Count; i++) {
                ShopTreeNodeView node = Instantiate(_nodeTemplate, _nodeParent);
                ((RectTransform)node.transform).anchoredPosition = PositionOf(places[i].Cell);
                node.SetIndex(i);
                node.gameObject.SetActive(true);
                node.OnClicked += OnNodeViewClicked;
                node.OnPointed += OnNodePointed;
                _nodes.Add(node);
                foreach (int before in places[i].OpensAfter)
                    AddLine(PositionOf(places[before].Cell), PositionOf(places[i].Cell), before, i);
            }

            FitToArea(places);
        }

        public override void SetNodes(IReadOnlyList<ShopTreeNodeDisplay> nodes) {
            _displays = nodes;
            for (int i = 0; i < _nodes.Count; i++)
                _nodes[i].Bind(nodes[i]);

            for (int i = 0; i < _lines.Count; i++) {
                bool isShown = nodes[_lineSources[i]].State != ShopTreeNodeState.Hidden
                    && nodes[_lineTargets[i]].State != ShopTreeNodeState.Hidden;
                _lines[i].gameObject.SetActive(isShown);
                _lines[i].color = LineColor(nodes[_lineTargets[i]]);
            }

            if (_pointed >= 0 && nodes[_pointed].State == ShopTreeNodeState.Hidden)
                _pointed = -1;

            _details.Show(nodes[_pointed >= 0 ? _pointed : FirstOpen(nodes)]);
        }

        private Vector2 PositionOf(Vector2 cell) =>
            new(cell.x * _cellSize.x, -cell.y * _cellSize.y);

        private Color LineColor(ShopTreeNodeDisplay target) =>
            target.State switch {
                ShopTreeNodeState.Bought => target.Accent,
                ShopTreeNodeState.Open => Color.Lerp(_lockedLineColor, target.Accent, _openLineShare),
                _ => _lockedLineColor
            };

        // From centre to centre: the tiles cover its ends.
        private void AddLine(Vector2 from, Vector2 to, int source, int target) {
            Vector2 way = to - from;
            Image line = Instantiate(_lineTemplate, _lineParent);
            RectTransform rect = line.rectTransform;
            rect.anchoredPosition = (from + to) * 0.5f;
            rect.sizeDelta = new Vector2(way.magnitude, _lineWidth);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            line.gameObject.SetActive(true);
            _lines.Add(line);
            _lineTargets.Add(target);
            _lineSources.Add(source);
        }

        private void FitToArea(IReadOnlyList<ShopTreeNodePlace> places) {
            if (places.Count == 0)
                return;

            Vector2 min = PositionOf(places[0].Cell);
            Vector2 max = min;
            foreach (ShopTreeNodePlace place in places) {
                min = Vector2.Min(min, PositionOf(place.Cell));
                max = Vector2.Max(max, PositionOf(place.Cell));
            }

            // Half a cell of room around the outer tiles.
            Vector2 size = max - min + _cellSize;
            Vector2 room = _area.rect.size;
            float scale = Mathf.Min(1f, room.x / size.x, room.y / size.y);
            _tree.localScale = new Vector3(scale, scale, 1f);
            _tree.anchoredPosition = (min + max) * (-0.5f * scale);
        }

        private static int FirstOpen(IReadOnlyList<ShopTreeNodeDisplay> nodes) {
            for (int i = 0; i < nodes.Count; i++)
                if (nodes[i].State == ShopTreeNodeState.Open)
                    return i;

            return 0;
        }

        private void Clear() {
            foreach (ShopTreeNodeView node in _nodes) {
                node.OnClicked -= OnNodeViewClicked;
                node.OnPointed -= OnNodePointed;
                Destroy(node.gameObject);
            }

            foreach (Image line in _lines)
                Destroy(line.gameObject);

            _nodes.Clear();
            _lines.Clear();
            _lineTargets.Clear();
            _lineSources.Clear();
            _pointed = -1;
        }

        private void OnNodePointed(int index) {
            _pointed = index;
            _details.Show(_displays[index]);
            InvokeNodePointed(index);
        }

        private void OnNodeViewClicked(int index) {
            if (Time.unscaledTime < _nextClickTime)
                return;

            _nextClickTime = Time.unscaledTime + _clickPauseSeconds;
            InvokeNodeClicked(index);
        }
    }
}
