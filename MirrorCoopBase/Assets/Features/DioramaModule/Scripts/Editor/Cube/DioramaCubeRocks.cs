using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace Features.DioramaModule.Editor.Cube {
    // Rocks with crystals on the taken cells and asteroids round the cube, from the models the game has.
    public sealed class DioramaCubeRocks {
        private const string ROCKS = "Assets/Global/Packages/PolyOne/Rocks Stylized/Prefabs/SM_Rocks_";
        private const string CRYSTALS = "Assets/Global/Packages/PLX/LivingCrystal01/PLX_Crystal_C";
        private const float ROCK_WIDTH = 3.05f;
        private const float ROCK_HEIGHT = 2.6f;
        private const float CAMERA_ROOM = 29f;

        private static readonly string[] ROCK_NUMBERS = { "01", "02", "03", "05", "07", "09" };

        private readonly Material _stone;
        private readonly Random _random;

        public DioramaCubeRocks(Material stone, int seed) {
            _stone = stone;
            _random = new Random(seed);
        }

        // Foot: the middle of the cell, its up is the face's.
        public void AddRock(Transform foot) {
            Transform rock = AddModel(foot, GetRock(), _stone);
            rock.localRotation = Quaternion.Euler(0f, _random.Next(4) * 90f, 0f);
            Fill(rock, new Vector3(ROCK_WIDTH, Range(0.8f, 1f) * ROCK_HEIGHT, ROCK_WIDTH));

            int crystals = 2 + _random.Next(2);
            for (int i = 0; i < crystals; i++) {
                float angle = (i + Range(0f, 0.6f)) * 2f * Mathf.PI / crystals;
                Transform crystal = AddModel(foot, CRYSTALS + _random.Next(2, 6) + ".prefab", null);
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                crystal.localRotation = Quaternion.FromToRotation(Vector3.up, Vector3.up + outward * 0.6f);
                float size = Range(0.9f, 1.5f);
                Fit(crystal, Vector3.one * size);
                crystal.localPosition += outward * Range(1.05f, 1.25f);
            }
        }

        public void AddAsteroids(Transform parent, int count) {
            for (int i = 0; i < count; i++) {
                Transform asteroid = AddModel(parent, GetRock(), _stone);
                asteroid.localRotation = Quaternion.Euler(Range(0f, 360f), Range(0f, 360f), Range(0f, 360f));
                Fit(asteroid, Vector3.one * Range(1.5f, 5f));
                asteroid.localPosition += GetAsteroidSpot(i * 2.4f);
            }
        }

        // Low and far: the camera comes near the cube on its way to the prize.
        private Vector3 GetAsteroidSpot(float angle) {
            while (true) {
                float distance = Range(10f, 36f);
                var spot = new Vector3(Mathf.Cos(angle) * distance, Range(-34f, -5f), Mathf.Sin(angle) * distance);
                if (spot.magnitude > CAMERA_ROOM)
                    return spot;
            }
        }

        private string GetRock() =>
            ROCKS + ROCK_NUMBERS[_random.Next(ROCK_NUMBERS.Length)] + ".prefab";

        private float Range(float from, float to) =>
            Mathf.Lerp(from, to, (float)_random.NextDouble());

        // Only what is seen of the model, in its finest detail.
        private static Transform AddModel(Transform parent, string path, Material material) {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null)
                throw new InvalidOperationException($"No model at {path}.");

            Transform root = new GameObject(model.name).transform;
            root.SetParent(parent, false);
            foreach (Renderer source in GetRenderers(model)) {
                Transform part = new GameObject(source.name).transform;
                part.SetParent(root, false);
                part.SetLocalPositionAndRotation(source.transform.position, source.transform.rotation);
                part.localScale = source.transform.lossyScale;
                part.gameObject.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                var renderer = part.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = material == null ? source.sharedMaterials : new[] { material };
            }

            return root;
        }

        private static IEnumerable<Renderer> GetRenderers(GameObject model) {
            var group = model.GetComponentInChildren<LODGroup>();
            IEnumerable<Renderer> renderers = group == null ? model.GetComponentsInChildren<MeshRenderer>() : group.GetLODs()[0].renderers;
            foreach (Renderer renderer in renderers)
                if (renderer is MeshRenderer && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null)
                    yield return renderer;
        }

        // Stretches the model to the whole box: a taken cell must look taken from every side.
        private static void Fill(Transform model, Vector3 size) {
            Quaternion turn = model.localRotation;
            model.localRotation = Quaternion.identity;
            Bounds bounds = GetBounds(model);
            var scale = new Vector3(size.x / bounds.size.x, size.y / bounds.size.y, size.z / bounds.size.z);
            var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.localScale = scale;
            model.SetLocalPositionAndRotation(turn * -Vector3.Scale(foot, scale), turn);
        }

        // Scales the model into the box and stands it on its parent's plane, in the middle.
        private static void Fit(Transform model, Vector3 size) {
            Bounds bounds = GetBounds(model);
            float width = Mathf.Min(size.x / bounds.size.x, size.z / bounds.size.z);
            float scale = Mathf.Min(width, size.y / bounds.size.y);
            model.localScale = Vector3.one * scale;
            var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.localPosition = -foot * scale;
        }

        // In the axes of the model's parent, for a model of scale one at its origin.
        private static Bounds GetBounds(Transform model) {
            var bounds = new Bounds();
            bool isEmpty = true;
            foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>()) {
                Matrix4x4 place = model.parent.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                foreach (Vector3 vertex in filter.sharedMesh.vertices) {
                    Vector3 point = place.MultiplyPoint3x4(vertex);
                    if (isEmpty)
                        bounds = new Bounds(point, Vector3.zero);
                    else
                        bounds.Encapsulate(point);
                    isEmpty = false;
                }
            }

            return bounds;
        }
    }
}
