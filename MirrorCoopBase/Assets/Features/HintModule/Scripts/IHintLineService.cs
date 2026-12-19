using System.Collections.Generic;
using Features.HintModule.Contracts;

namespace Features.HintModule {
    public interface IHintLineService {
        // The lines of what is under the crosshair, then those of the item in the hand; either may be null. A hint of
        // both is one line. The list is reused by the next call.
        public IReadOnlyList<HintLine> Build(InteractionHint hovered, bool isUsable, InteractionHint held);
    }
}
