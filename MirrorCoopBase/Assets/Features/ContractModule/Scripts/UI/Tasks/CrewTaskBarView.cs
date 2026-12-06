using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.UI.Tasks {
    // The crew's task bar under the hull bar: rows taken from the row template, one per task; an urgent row is red
    // and its background pulses.
    public sealed class CrewTaskBarView : CrewTaskBarViewBase {
        [SerializeField] private GameObject _content;
        [SerializeField] private Transform _rowsRoot;
        [SerializeField] private CrewTaskRow _rowTemplate;
        [Header("Normal task")]
        [SerializeField] private Color _normalMarker = new Color(0.75f, 0.72f, 0.85f, 1f);
        [SerializeField] private Color _normalText = new Color(0.9f, 0.88f, 0.95f, 1f);
        [SerializeField] private Color _normalBackground = new Color(0.08f, 0.06f, 0.14f, 0.7f);
        [Header("Ready to go")]
        [SerializeField] private Color _readyMarker = new Color(0.35f, 0.9f, 0.5f, 1f);
        [SerializeField] private Color _readyText = new Color(0.6f, 1f, 0.7f, 1f);
        [SerializeField] private Color _readyBackground = new Color(0.06f, 0.16f, 0.1f, 0.75f);
        [Header("Urgent task")]
        [SerializeField] private Color _urgentMarker = new Color(1f, 0.3f, 0.3f, 1f);
        [SerializeField] private Color _urgentText = new Color(1f, 0.85f, 0.85f, 1f);
        [SerializeField] private Color _urgentBackground = new Color(0.55f, 0.06f, 0.08f, 0.85f);
        [Tooltip("Pulses of an urgent row's background per second.")]
        [SerializeField, Min(0.1f)] private float _urgentPulsesPerSecond = 1.2f;
        [Tooltip("The lowest share of the urgent background's alpha in a pulse.")]
        [SerializeField, Range(0f, 1f)] private float _urgentPulseMin = 0.35f;

        private readonly List<CrewTaskRow> _rows = new List<CrewTaskRow>();
        private bool _hasUrgent;

        private void Awake() =>
            _rowTemplate.Hide();

        private void Update() {
            if (_hasUrgent == false)
                return;

            float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _urgentPulsesPerSecond * 2f * Mathf.PI);
            float alpha = _urgentBackground.a * Mathf.Lerp(_urgentPulseMin, 1f, wave);
            foreach (CrewTaskRow row in _rows) {
                if (row.isActiveAndEnabled && row.Kind == CrewTaskKind.Urgent)
                    row.SetBackgroundAlpha(alpha);
            }
        }

        public override void SetTasks(IReadOnlyList<CrewTask> tasks) {
            _content.SetActive(tasks.Count > 0);
            _hasUrgent = false;
            for (int i = 0; i < tasks.Count; i++) {
                CrewTask task = tasks[i];
                _hasUrgent |= task.Kind == CrewTaskKind.Urgent;
                GetRow(i).Show(task, MarkerOf(task.Kind), TextOf(task.Kind), BackgroundOf(task.Kind));
            }

            for (int i = tasks.Count; i < _rows.Count; i++)
                _rows[i].Hide();
        }

        private CrewTaskRow GetRow(int index) {
            while (_rows.Count <= index)
                _rows.Add(Instantiate(_rowTemplate, _rowsRoot));
            return _rows[index];
        }

        private Color MarkerOf(CrewTaskKind kind) =>
            kind switch {
                CrewTaskKind.Urgent => _urgentMarker,
                CrewTaskKind.Ready => _readyMarker,
                _ => _normalMarker
            };

        private Color TextOf(CrewTaskKind kind) =>
            kind switch {
                CrewTaskKind.Urgent => _urgentText,
                CrewTaskKind.Ready => _readyText,
                _ => _normalText
            };

        private Color BackgroundOf(CrewTaskKind kind) =>
            kind switch {
                CrewTaskKind.Urgent => _urgentBackground,
                CrewTaskKind.Ready => _readyBackground,
                _ => _normalBackground
            };
    }
}
