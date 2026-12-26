using System.Collections.Generic;
using System.Linq;
using Features.DioramaModule.Maze;
using NUnit.Framework;
using UnityEngine;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaMazeTests {
        private static IEnumerable<int> Seeds => Enumerable.Range(0, 40);

        [Test]
        public void WhenAMazeIsPlanned_ThenEveryCellCanBeReached() {
            foreach (int seed in Seeds) {
                DioramaMazeLayout layout = DioramaMazeLayout.Create(seed);
                var seen = new HashSet<Vector2Int> { DioramaMazeLayout.START };
                var queue = new Queue<Vector2Int>(seen);
                while (queue.Count > 0)
                    foreach (Vector2Int next in layout.GetOpen(queue.Dequeue()))
                        if (seen.Add(next))
                            queue.Enqueue(next);

                Assert.AreEqual(DioramaMazeLayout.SIZE * DioramaMazeLayout.SIZE, seen.Count, $"seed {seed}");
            }
        }

        [Test]
        public void WhenTheSeedIsTheSame_ThenSoIsTheMaze() {
            DioramaMazeLayout first = DioramaMazeLayout.Create(7);
            DioramaMazeLayout second = DioramaMazeLayout.Create(7);

            for (int i = 0; i < DioramaMazeLayout.WALLS; i++)
                Assert.AreEqual(first.IsStanding(i), second.IsStanding(i));
        }
    }
}
