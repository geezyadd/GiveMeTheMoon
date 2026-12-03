using System.Collections.Generic;
using Features.PoiEyeModule.Core;
using Features.PoiPathModule;

namespace Features.PoiEyeModule {
    public interface IPoiEyeWalkerReader {
        // Server: every player's body as the path saw it on its last physics step.
        public void Read(PoiPath path, List<PoiEyeWalker> walkers);
    }
}
