using Features.DioramaModule.Level;
using UnityEngine;

namespace Features.DioramaModule.Maze {
    // Who looks into the maze touches nothing: they only see where the runner is and faces, and talk.
    public sealed class DioramaMazeGuide : DioramaWatchHand {
        [Tooltip("Shown only to who looks.")]
        [SerializeField] private GameObject _signs;

        private void Awake() =>
            _signs.SetActive(false);

        private void OnDisable() =>
            End();

        public override void Begin() =>
            _signs.SetActive(true);

        public override void End() =>
            _signs.SetActive(false);
    }
}
