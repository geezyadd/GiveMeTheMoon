using UnityEngine;

namespace Features.PoiChallengeModule {
    // A reward gate the crew opens by naming the right constellation (the fake cards' plates): the reward names the
    // guessed constellation and goes straight into the hands of whoever guessed it.
    public interface IPoiGuessRewardGate : IPoiRewardGate {
        // The server only, once open: the catalog id of the constellation the crew guessed.
        public string GuessedConstellationId { get; }

        // The server only: hands the laid-out reward to whoever guessed; with their hands full it stays where it lies.
        public void ServerHandOver(GameObject reward);
    }
}
