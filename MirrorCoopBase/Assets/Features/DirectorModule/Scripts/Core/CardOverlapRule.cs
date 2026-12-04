namespace Features.DirectorModule.Scripts.Core {
    // One card at a time: no new threat while a threat still runs or a positive card (the trader's island) stands,
    // and no positive card while either runs. A card that does all it does at once is never running.
    public static class CardOverlapRule {
        public static bool CanStartThreat(int runningThreats, int runningPositives) =>
            runningThreats == 0 && runningPositives == 0;

        public static bool CanStartPositive(int runningThreats, int runningPositives) =>
            runningThreats == 0 && runningPositives == 0;
    }
}
