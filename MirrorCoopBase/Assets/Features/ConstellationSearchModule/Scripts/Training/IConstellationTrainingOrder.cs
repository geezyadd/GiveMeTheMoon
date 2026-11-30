using System.Collections.Generic;

namespace Features.ConstellationSearchModule.Scripts.Training {
    public interface IConstellationTrainingOrder {
        // Replaces the list with the catalog indices 0 to count - 1, each once, in the order of one course.
        public void Fill(List<int> order, int count);
    }
}
