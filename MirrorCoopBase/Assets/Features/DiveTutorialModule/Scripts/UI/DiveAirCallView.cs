using UnityEngine;

namespace Features.DiveTutorialModule.UI {
    // The line under the air bar that asks to reach the platform before the air runs out.
    public sealed class DiveAirCallView : DiveAirCallViewBase {
        [SerializeField] private GameObject _content;

        public override void SetCallVisible(bool isVisible) =>
            _content.SetActive(isVisible);
    }
}
