using UnityEngine;

namespace Features.DioramaModule.Claw {
    // What the machine plays along with the claw, on every peer from what the claw does there: nothing is sent for it.
    public sealed class DioramaClawShow : MonoBehaviour {
        [SerializeField] private DioramaClawPanel _panel;
        [SerializeField] private DioramaClawEyes _eyes;
        [SerializeField] private DioramaClawBulbs _bulbs;

        // Every physics step.
        public void Step(in DioramaClawState state, Vector3 place, Vector2 velocity, bool isWon) {
            _panel.Step(state, velocity);
            _eyes.Look(place);
            _bulbs.Play(isWon, state.Phase != DioramaClawPhase.Free || velocity.sqrMagnitude > 0.05f);
        }
    }
}
