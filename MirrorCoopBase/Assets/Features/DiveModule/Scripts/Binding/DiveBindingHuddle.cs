using System;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // Where the binding bomb's rocks strike each other: each comes straight in until it touches the orb or a rock that
    // is nearer, so they end pressed together and not inside each other. Rocks count as balls; offsets are from the orb.
    public static class DiveBindingHuddle {
        private const float MIN_LENGTH = 0.01f;

        public static Vector3[] Targets(Vector3[] offsets, float[] radii, float orbRadius) {
            int count = offsets.Length;
            int[] order = new int[count];
            float[] nearness = new float[count];
            for (int i = 0; i < count; i++) {
                order[i] = i;
                nearness[i] = offsets[i].magnitude - radii[i];
            }

            Array.Sort(nearness, order);
            Vector3[] targets = new Vector3[count];
            for (int place = 0; place < count; place++) {
                int rock = order[place];
                Vector3 inFrom = offsets[rock].magnitude > MIN_LENGTH ? offsets[rock].normalized : Vector3.up;
                float distance = orbRadius + radii[rock];
                for (int other = 0; other < place; other++)
                    distance = Mathf.Max(distance, TouchDistance(inFrom, targets[order[other]], radii[rock] + radii[order[other]]));

                targets[rock] = inFrom * distance;
            }

            return targets;
        }

        // How far out along the way a ball first touches one at the other place; 0 when it passes by.
        private static float TouchDistance(Vector3 inFrom, Vector3 other, float gap) {
            float along = Vector3.Dot(inFrom, other);
            float aside = other.sqrMagnitude - along * along;
            float reach = gap * gap - aside;
            return reach <= 0f ? 0f : along + Mathf.Sqrt(reach);
        }
    }
}
