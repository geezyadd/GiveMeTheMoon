using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // The game's own models as toys: their meshes without anything else of the prefab, brought to a size.
    public static class ToyModels {
        // Only what is seen of the model, in its finest detail.
        public static Transform AddModel(Transform parent, string path, Material material) {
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
        public static void Fill(Transform model, Vector3 size) {
            Quaternion turn = model.localRotation;
            model.localRotation = Quaternion.identity;
            Bounds bounds = GetBounds(model);
            var scale = new Vector3(size.x / bounds.size.x, size.y / bounds.size.y, size.z / bounds.size.z);
            var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.localScale = scale;
            model.SetLocalPositionAndRotation(turn * -Vector3.Scale(foot, scale), turn);
        }

        // Scales the model into the box and stands it on its parent's plane, in the middle.
        public static void Fit(Transform model, Vector3 size) {
            Bounds bounds = GetBounds(model);
            float width = Mathf.Min(size.x / bounds.size.x, size.z / bounds.size.z);
            float scale = Mathf.Min(width, size.y / bounds.size.y);
            model.localScale = Vector3.one * scale;
            var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.localPosition = -foot * scale;
        }

        // Stretches what is in the holder, as it is turned there, to the whole box standing on the holder's parent's plane.
        public static void Stretch(Transform holder, Vector3 size) {
            Bounds bounds = GetBounds(holder);
            var scale = new Vector3(size.x / bounds.size.x, size.y / bounds.size.y, size.z / bounds.size.z);
            holder.localScale = scale;
            holder.localPosition = -Vector3.Scale(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z), scale);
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
