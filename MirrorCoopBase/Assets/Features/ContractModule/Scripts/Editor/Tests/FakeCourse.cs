using System;
using System.Collections.Generic;
using Features.ConstellationSearchModule.Scripts.Course;

namespace Features.ContractModule.Editor.Tests {
    // A course that runs until it is stopped or the test completes it.
    public sealed class FakeCourse : IConstellationCourseService {
        public List<string> Started { get; } = new();
        public bool IsRunning { get; private set; }

        public event Action OnServerCompleted;

        public bool ServerStart(IReadOnlyList<string> constellationIds) {
            Started.AddRange(constellationIds);
            IsRunning = true;
            return true;
        }

        public void ServerStop() =>
            IsRunning = false;

        public void Complete() {
            IsRunning = false;
            OnServerCompleted?.Invoke();
        }
    }
}
