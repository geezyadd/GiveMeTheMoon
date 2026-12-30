using System;
using UnityEngine;

namespace Features.DiveModule.Pooling {
    // How many rocks of every size class are made ahead: the pieces of the biggest rocks when they fall wholly apart.
    public static class DiveRockStockRule {
        // Falls: how many such rocks at once.
        public static int[] CountsOf(DiveAsteroidSizeClass[] classes, int falls) {
            var counts = new int[classes.Length];
            for (int first = 0; first < classes.Length; first++) {
                int count = falls;
                int broken = first;
                // No class falls apart into more kinds one after another than there are.
                for (int step = 0; step < classes.Length; step++) {
                    int piece = PieceOf(classes, broken);
                    if (piece < 0)
                        break;

                    count *= classes[broken].ShardCount;
                    counts[piece] = Mathf.Max(counts[piece], count);
                    broken = piece;
                }
            }

            return counts;
        }

        private static int PieceOf(DiveAsteroidSizeClass[] classes, int index) {
            string name = classes[index].ShardClassName;
            return string.IsNullOrEmpty(name) ? -1 : Array.FindIndex(classes, sizeClass => sizeClass.Name == name);
        }
    }
}
