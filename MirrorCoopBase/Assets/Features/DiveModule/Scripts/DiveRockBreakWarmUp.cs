using Features.VfxModule;
using Zenject;

namespace Features.DiveModule {
    // Makes the effects of a breaking rock at the start of the game: made at the first broken rock, they held a frame up.
    public sealed class DiveRockBreakWarmUp : IInitializable {
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly IVfxService _vfx;

        public DiveRockBreakWarmUp(DiveAsteroidFieldConfiguration configuration, IVfxService vfx) {
            _configuration = configuration;
            _vfx = vfx;
        }

        public void Initialize() {
            if (_configuration.BreakFlash != null)
                _vfx.Prepare(_configuration.BreakFlash);
            if (_configuration.BreakSparks != null)
                _vfx.Prepare(_configuration.BreakSparks);
        }
    }
}
