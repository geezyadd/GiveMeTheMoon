using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // Writes baked meshes and prefabs over the assets that are there.
    public static class ToyAssets {
        public static void Save(string path, Action<GameObject> fill) {
            var root = new GameObject(Path.GetFileNameWithoutExtension(path));
            try {
                fill(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            } finally {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void AddMesh(Transform parent, Mesh mesh, Material material) {
            Transform child = AddChild(parent, mesh.name);
            child.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            child.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        public static Transform AddChild(Transform parent, string name) {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }

        // Into the asset that is there: whoever uses it keeps the reference.
        public static Mesh SaveMesh(string folder, Mesh mesh) {
            string path = $"{folder}/{mesh.name}.asset";
            var saved = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (saved == null) {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            EditorUtility.CopySerialized(mesh, saved);
            saved.UploadMeshData(false);
            EditorUtility.SetDirty(saved);
            UnityEngine.Object.DestroyImmediate(mesh);
            return saved;
        }
    }
}
