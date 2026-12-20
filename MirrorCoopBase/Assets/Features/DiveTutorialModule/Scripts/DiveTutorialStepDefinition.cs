using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // How a step is told: its hint lines, next to a marker on the rock or in the corner.
    [Serializable]
    public sealed class DiveTutorialStepDefinition {
        [SerializeField] private DiveTutorialStep _step;
        [SerializeField] private HintType[] _hints = { };
        [Tooltip("The rock gets a marker with the lines to the right of it, an arrow at the screen's edge while the rock is out of view. Off: the lines are in the corner.")]
        [SerializeField] private bool _marksRock;

        public DiveTutorialStep Step => _step;
        public IReadOnlyList<HintType> Hints => _hints;
        public bool MarksRock => _marksRock;
    }
}
