using System;
using UnityEngine;

namespace Features.DiveTutorialModule {
    // The local player's tutorial now: the step (None = nothing is shown) and the rock it is about.
    public sealed class DiveTutorialModel {
        public DiveTutorialStep Step { get; private set; }
        public Transform Rock { get; private set; }
        // The local player has learned it all this run, or the run has no tutorial.
        public bool IsOver { get; private set; }

        public event Action OnStepChanged;

        public void SetOver(bool isOver) =>
            IsOver = isOver;

        public void Set(DiveTutorialStep step, Transform rock) {
            Rock = rock;
            if (Step == step)
                return;

            Step = step;
            OnStepChanged?.Invoke();
        }
    }
}
