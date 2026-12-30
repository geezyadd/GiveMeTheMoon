using System.Collections.Generic;
using Features.DioramaModule.Claw;
using Features.DioramaModule.Editor.Cube;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The toys of the heap: one armchair many times. The first eight, two on each other, stand round the pit the runner
    // begins in, too high to climb; the ninth lies over it, the rest make the heap.
    public static class DioramaClawToyModels {
        public static readonly Vector3 SIZE = new(2.6f, 2.5f, 2.6f);

        private const string CHAIR = "Assets/Features/DiveModule/GameResources/Prefabs/Props/DiveProp_ArmchairWinston.prefab";
        // The model stands askew; so turned it looks along the blue axis.
        private const float MODEL_TURN = 26f;
        // What is seen is a little more than the box and lower, or those thrown on each other would hang in the air.
        private const float LOOK_SHARE = 1.12f;
        private const float SINK = 0.18f;

        // The place of its box, and how the chair lies in it: thrown in, not put there. Round the pit the boxes stand like a
        // pinwheel's wings, so that it is narrower than the one over it.
        private static readonly (Vector3 place, Vector3 tumble)[] CHAIRS = {
            (new(-4.3f, 0f, 0.2f), new(-14f, 250f, 8f)), (new(0.5f, 0f, -0.2f), new(-12f, 105f, -10f)), (new(-2.1f, 0f, -2.4f), new(-16f, 192f, 9f)), (new(-1.7f, 0f, 2.4f), new(-10f, 10f, -8f)),
            (new(-4.3f, 2.5f, 0.2f), new(-78f, 215f, 14f)), (new(0.5f, 2.5f, -0.2f), new(12f, 160f, -76f)), (new(-2.1f, 2.5f, -2.4f), new(-20f, 158f, 16f)), (new(-1.7f, 2.5f, 2.4f), new(-18f, 200f, -12f)),
            (new(-1.9f, 5f, 0f), new(-24f, 200f, 15f)),
            (new(-5.1f, 0f, -3f), new(-8f, 150f, 82f)), (new(-5.1f, 2.5f, -3f), new(-22f, 165f, -18f)), (new(1.2f, 0f, -3.2f), new(-62f, 172f, 10f)), (new(1.3f, 0f, 3f), new(-15f, 170f, 12f))
        };

        public static DioramaClawToy[] Add(Transform parent) {
            var toys = new List<DioramaClawToy>();
            foreach ((Vector3 place, Vector3 tumble) in CHAIRS) {
                Transform root = ToyAssets.AddChild(parent, $"Chair{toys.Count}");
                root.localPosition = place;
                Transform look = ToyAssets.AddChild(root, "Look");
                Transform stretched = ToyAssets.AddChild(look, "Stretched");
                ToyModels.AddModel(stretched, CHAIR, null).localRotation = Quaternion.Euler(tumble) * Quaternion.Euler(0f, MODEL_TURN, 0f);
                ToyModels.Stretch(stretched, SIZE * LOOK_SHARE);
                stretched.localPosition += Vector3.down * SINK;
                toys.Add(AddBody(root, look));
            }

            return toys.ToArray();
        }

        private static DioramaClawToy AddBody(Transform root, Transform look) {
            var body = root.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            // The whole box: a runner must not find a way up between the arms and the back.
            var solid = root.gameObject.AddComponent<BoxCollider>();
            solid.center = Vector3.up * (SIZE.y * 0.5f);
            solid.size = SIZE;

            var component = root.gameObject.AddComponent<DioramaClawToy>();
            var toy = new SerializedObject(component);
            toy.FindProperty("_body").objectReferenceValue = body;
            toy.FindProperty("_look").objectReferenceValue = look;
            toy.FindProperty("_size").vector3Value = SIZE;
            SetAll(toy.FindProperty("_solids"), new Object[] { solid });
            SetAll(toy.FindProperty("_renderers"), look.GetComponentsInChildren<MeshRenderer>());
            toy.ApplyModifiedPropertiesWithoutUndo();
            return component;
        }

        private static void SetAll(SerializedProperty list, Object[] values) {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
