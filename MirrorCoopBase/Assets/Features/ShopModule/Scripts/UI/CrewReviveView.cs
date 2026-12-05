using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using UnityEngine;

namespace Features.ShopModule.Scripts.UI {
    // The shop window's crew tab: one row per dead crewmate who can be bought back, a note when there is nobody.
    public sealed class CrewReviveView : CrewReviveViewBase {
        [SerializeField] private CrewReviveRow _rowTemplate;
        [SerializeField] private RectTransform _rowParent;
        [SerializeField] private GameObject _emptyNote;

        private readonly List<CrewReviveRow> _rows = new();

        public override void DisposeView() {
            foreach (CrewReviveRow row in _rows)
                row.OnReviveClicked -= OnRowReviveClicked;

            base.DisposeView();
        }

        public override void SetCrew(IReadOnlyList<CrewReviveDisplay> crew) {
            _rowTemplate.gameObject.SetActive(false);
            _emptyNote.SetActive(crew.Count == 0);
            while (_rows.Count < crew.Count)
                _rows.Add(CreateRow());

            for (int i = 0; i < _rows.Count; i++) {
                bool isUsed = i < crew.Count;
                _rows[i].gameObject.SetActive(isUsed);
                if (isUsed)
                    _rows[i].Bind(crew[i]);
            }
        }

        private CrewReviveRow CreateRow() {
            CrewReviveRow row = Instantiate(_rowTemplate, _rowParent);
            row.OnReviveClicked += OnRowReviveClicked;
            return row;
        }

        private void OnRowReviveClicked(PlayerKey player) =>
            InvokeReviveClicked(player);
    }
}
