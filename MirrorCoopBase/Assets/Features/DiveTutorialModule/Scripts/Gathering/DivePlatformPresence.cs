using Features.CharacterMovableModule.Scripts;
using Features.ShipModule.Scripts.Overboard;

namespace Features.DiveTutorialModule.Gathering {
    // Whether a player is on the platform: in its overboard area and not drifting. A jump on it still counts; one who
    // left it counts again only once its gravity is back over the floor.
    public sealed class DivePlatformPresence {
        private readonly OverboardArea _platform;
        private readonly IShipOverboardRule _overboardRule;

        public DivePlatformPresence(OverboardArea platform, IShipOverboardRule overboardRule) {
            _platform = platform;
            _overboardRule = overboardRule;
        }

        public bool IsOn(CharacterMovableBase movable) =>
            movable.IsDrifting == false && _platform.Contains(_overboardRule, movable.DrivenBody.Position);
    }
}
