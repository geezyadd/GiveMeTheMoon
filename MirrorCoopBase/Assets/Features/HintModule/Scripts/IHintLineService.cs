using System.Collections.Generic;
using Features.HintModule.Contracts;

namespace Features.HintModule {
    public interface IHintLineService {
        // The guide's lines, the lines of what is under the crosshair, then those of the item in the
        // hand; either object may be null. A hint of both is one line. The list is reused by the next call.
        public IReadOnlyList<HintLine> Build(IReadOnlyList<HintType> guide, InteractionHint hovered, bool isUsable, InteractionHint held);

        // The line of one hint.
        public HintLine Build(HintType hint);
    }
}
