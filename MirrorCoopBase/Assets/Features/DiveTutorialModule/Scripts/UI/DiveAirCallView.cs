using UnityEngine;

namespace Features.DiveTutorialModule.UI {
    // The line that asks to reach the platform before the air runs out. It lies inside the air bar, so it is seen only
    // together with the bar.
    public sealed class DiveAirCallView : DiveAirCallViewBase {
        [SerializeField] private GameObject _content;

        public override void SetCallVisible(bool isVisible) =>
            _content.SetActive(isVisible);
    }
}
