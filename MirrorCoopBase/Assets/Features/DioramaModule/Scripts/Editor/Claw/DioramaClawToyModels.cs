using System.Collections.Generic;
using Features.DioramaModule.Claw;
using Features.DioramaModule.Editor.Cube;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The toys of the heap: one armchair many times. The first eight, two on each other, stand with their backs to the pit
    // the runner begins in, too high to climb; the ninth lies over it, the rest make the heap.
    public static class DioramaClawToyModels {
        public static readonly Vector3 SIZE = new(2.6f, 2.5f, 2.6f);

        private const string CHAIR = "Assets/Features/DiveModule/GameResources/Prefabs/Props/DiveProp_ArmchairWinston.prefab";
        // The model stands askew; so turned it looks along the blue axis.
        private const float MODEL_TURN = 26f;

        // The place, where the chair looks (a quarter turn is 1), and how far askew it is, which only the eye sees. Round the
        // pit they stand like a pinwheel's wings, so that it is narrower than the chair over it.
        private static readonly (Vector3 place, int turn, float askew)[] CHAIRS = {
            (new(-3.6f, 0f, 0.2f), 3, 0f), (new(1.2f, 0f, -0.2f), 1, 0f), (new(-1.4f, 0f, -2.4f), 2, 0f), (new(-1f, 0f, 2.4f), 0, 0f),
            (new(-3.6f, 2.5f, 0.2f), 3, 0f), (new(1.2f, 2.5f, -0.2f), 1, 0f), (new(-1.4f, 2.5f, -2.4f), 2, 0f), (new(-1f, 2.5f, 2.4f), 0, 0f),
            (new(-1.2f, 5f, 0f), 2, 0f),
            (new(-4.4f, 0f, -3f), 2, -4f), (new(-4.4f, 2.5f, -3f), 2, 5f), (new(1.9f, 0f, -3.2f), 2, 5f), (new(2.2f, 0f, 2.9f), 2, -5f)
        };

        // What is solid of it, as shares of its box: from and to. The seat, the back, the arms and the wings over them.
        private static readonly (Vector3 from, Vector3 to)[] SOLIDS = {
            (new(0f, 0f, 0f), new(1f, 0.43f, 1f)), (new(0f, 0f, 0f), new(1f, 1f, 0.33f)),
            (new(0f, 0f, 0f), new(0.23f, 0.57f, 1f)), (new(0.77f, 0f, 0f), new(1f, 0.57f, 1f)),
            (new(0f, 0f, 0f), new(0.23f, 0.88f, 0.6f)), (new(0.77f, 0f, 0f), new(1f, 0.88f, 0.6f))
        };

        public static DioramaClawToy[] Add(Transform parent) {
            var toys = new List<DioramaClawToy>();
            foreach ((Vector3 place, int turn, float askew) in CHAIRS) {
                Transform root = ToyAssets.AddChild(parent, $"Chair{toys.Count}");
                root.localPosition = place;
                Quaternion facing = Quaternion.Euler(0f, turn * 90f, 0f);
                Transform look = ToyAssets.AddChild(root, "Look");
                Transform holder = ToyAssets.AddChild(look, "Turned");
                holder.localRotation = facing * Quaternion.Euler(0f, askew, 0f);
                Transform stretched = ToyAssets.AddChild(holder, "Stretched");
                ToyModels.AddModel(stretched, CHAIR, null).localRotation = Quaternion.Euler(0f, MODEL_TURN, 0f);
                ToyModels.Stretch(stretched, SIZE);
                toys.Add(AddBody(root, look, facing));
            }

            return toys.ToArray();
        }

        private static DioramaClawToy AddBody(Transform root, Transform look, Quaternion facing) {
            var body = root.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            Transform solid = ToyAssets.AddChild(root, "Solid");
            solid.localRotation = facing;
            foreach ((Vector3 from, Vector3 to) in SOLIDS) {
                var box = solid.gameObject.AddComponent<BoxCollider>();
                box.center = Vector3.Scale((from + to) * 0.5f - new Vector3(0.5f, 0f, 0.5f), SIZE);
                box.size = Vector3.Scale(to - from, SIZE);
            }

            var component = root.gameObject.AddComponent<DioramaClawToy>();
            var toy = new SerializedObject(component);
            toy.FindProperty("_body").objectReferenceValue = body;
            toy.FindProperty("_look").objectReferenceValue = look;
            toy.FindProperty("_size").vector3Value = SIZE;
            SetAll(toy.FindProperty("_solids"), solid.GetComponents<BoxCollider>());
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
