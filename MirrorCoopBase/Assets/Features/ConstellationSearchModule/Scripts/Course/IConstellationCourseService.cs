using System;
using System.Collections.Generic;

namespace Features.ConstellationSearchModule.Scripts.Course {
    // Server: the crew looks for a list of constellations, one search after another (the lobby's training, a
    // contract's observatory).
    public interface IConstellationCourseService {
        public bool IsRunning { get; }

        // The last constellation of the list was found, revealed and looked at; a stopped course does not raise it.
        public event Action OnServerCompleted;

        // False: a course runs already, the list is empty or no search can run here.
        public bool ServerStart(IReadOnlyList<string> constellationIds);
        // Ends the search: the chart and the constellation on the sky fade out. Ignored while no course runs.
        public void ServerStop();
    }
}
