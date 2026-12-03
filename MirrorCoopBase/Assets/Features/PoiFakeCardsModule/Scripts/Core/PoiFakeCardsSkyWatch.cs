namespace Features.PoiFakeCardsModule.Core {
    // Who sees the riddle's constellation: only the player at the telescope now (by the network id of their player
    // object), and only while a set runs. Told every server step who sits there and which set runs (0: none, solved or
    // stopped); answers whom to take it from (they got up, died, left, were thrown off, or the set changed) and whom to
    // show it to (a new observer, or the same one for a new set).
    public sealed class PoiFakeCardsSkyWatch {
        public const uint NOBODY = 0;

        private uint _viewer;
        private int _shownSet;

        public PoiFakeCardsSkyChange Step(uint observer, int runningSet) {
            uint viewer = runningSet > 0 ? observer : NOBODY;
            if (viewer == _viewer && runningSet == _shownSet)
                return new PoiFakeCardsSkyChange(NOBODY, NOBODY);

            uint hideFrom = _viewer != viewer ? _viewer : NOBODY;
            _viewer = viewer;
            _shownSet = runningSet;
            return new PoiFakeCardsSkyChange(hideFrom, viewer);
        }
    }
}
