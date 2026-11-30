using System.Collections.Generic;
using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.Training {
    // A new random order for every course (a Fisher-Yates shuffle: every order is equally likely).
    public sealed class RandomConstellationTrainingOrder : IConstellationTrainingOrder {
        public void Fill(List<int> order, int count) {
            order.Clear();
            for (int i = 0; i < count; i++)
                order.Add(i);

            for (int i = count - 1; i > 0; i--) {
                int other = Random.Range(0, i + 1);
                (order[i], order[other]) = (order[other], order[i]);
            }
        }
    }
}
