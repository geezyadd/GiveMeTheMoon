using System.Collections.Generic;
using Features.ConstellationSearchModule.Scripts.Training;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // The catalog backwards, and how many courses asked for an order.
    public sealed class FakeTrainingOrder : IConstellationTrainingOrder {
        public int Fills { get; private set; }

        public void Fill(List<int> order, int count) {
            Fills++;
            order.Clear();
            for (int i = count - 1; i >= 0; i--)
                order.Add(i);
        }
    }
}
