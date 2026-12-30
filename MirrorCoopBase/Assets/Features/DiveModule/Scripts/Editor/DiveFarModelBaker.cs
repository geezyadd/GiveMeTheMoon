using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.DiveModule.Editor {
    // Makes the far models of what stands in the dive in many pieces: the islands, the shop's van, the fridges. From afar
    // one renderer shows all of it, the same model with a submesh per material. Run the menu again after changing one of these models.
    public static class DiveFarModelBaker {
        private const string SCENE = "Assets/Features/GameCoreModule/GameResources/Scenes/DiveScene.unity";
        private const string PREFABS = "Assets/Features/DiveModule/GameResources/Prefabs/";
        private const string MESHES = "Assets/Features/DiveModule/GameResources/Meshes/Far/";
        private const string FAR_NAME = "FarModel";
        // The least height on the screen, a share of it with the LOD bias (2) in, at a field of view of 100 degrees: past
        // 65 m for the shop's island and 50 m for the rest, where no shadow is drawn any more.
        private const float SHOP_ISLAND_HEIGHT = 0.36f;
        private const float AIR_ISLAND_HEIGHT = 0.23f;
        private const float VAN_HEIGHT = 0.21f;
        private const float FRIDGE_HEIGHT = 0.03f;
        private const float FRIDGE_GONE_HEIGHT = 0.004f;

        [MenuItem("Tools/Dive/Bake far models")]
        public static void BakeAll() {
            if (AssetDatabase.IsValidFolder(MESHES.TrimEnd('/')) == false)
                AssetDatabase.CreateFolder("Assets/Features/DiveModule/GameResources/Meshes", "Far");

            BakePrefab(PREFABS + "DiveAirIsland.prefab", "Island", "Island_Far", AIR_ISLAND_HEIGHT, 0f);
            BakePrefab(PREFABS + "Props/DiveProp_Grove1976.prefab", "", "Grove1976_Far", FRIDGE_HEIGHT, FRIDGE_GONE_HEIGHT);
            BakePrefab(PREFABS + "Props/DiveProp_Riviera1954.prefab", "", "Riviera1954_Far", FRIDGE_HEIGHT, FRIDGE_GONE_HEIGHT);
            BakeScene();
            AssetDatabase.SaveAssets();
        }

        private static void BakePrefab(string path, string child, string meshName, float height, float goneHeight) {
            using (var prefab = new PrefabUtility.EditPrefabContentsScope(path)) {
                Transform root = prefab.prefabContentsRoot.transform;
                Bake(child == "" ? root : root.Find(child), meshName, height, goneHeight);
            }

            // Saving a prefab's contents clears its network id, and clients could not spawn it; saving the asset gives it back.
            PrefabUtility.SavePrefabAsset(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        }

        private static void BakeScene() {
            var scene = EditorSceneManager.OpenScene(SCENE, OpenSceneMode.Additive);
            Transform platform = scene.GetRootGameObjects().First(root => root.name == "DivePlatform").transform;
            Bake(platform.Find("Island"), "Island_Far", SHOP_ISLAND_HEIGHT, 0f);
            Bake(platform.Find("ShopKiosk"), "ShopVan_Far", VAN_HEIGHT, 0f);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.CloseScene(scene, true);
        }

        private static void Bake(Transform root, string meshName, float height, float goneHeight) {
            Transform old = root.Find(FAR_NAME);
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            MeshRenderer[] near = root.GetComponentsInChildren<MeshRenderer>().Where(IsShown).ToArray();
            Mesh mesh = EmptyMeshAt(MESHES + meshName + ".asset");
            Material[] materials = Combine(root, near, mesh);

            var far = new GameObject(FAR_NAME, typeof(MeshFilter), typeof(MeshRenderer));
            far.layer = near[0].gameObject.layer;
            far.transform.SetParent(root, false);
            far.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = far.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            // The shadows end long before anything is this far.
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            if (root.TryGetComponent(out LODGroup group) == false)
                group = root.gameObject.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(height, near), new LOD(goneHeight, new Renderer[] { renderer }) });
            group.RecalculateBounds();
        }

        private static bool IsShown(MeshRenderer renderer) =>
            renderer.enabled && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null;

        private static Material[] Combine(Transform root, MeshRenderer[] renderers, Mesh whole) {
            var pieces = new Dictionary<Material, List<CombineInstance>>();
            foreach (MeshRenderer renderer in renderers) {
                Mesh source = renderer.GetComponent<MeshFilter>().sharedMesh;
                Material[] worn = renderer.sharedMaterials;
                for (int i = 0; i < source.subMeshCount; i++) {
                    Material material = worn[Mathf.Min(i, worn.Length - 1)];
                    if (pieces.TryGetValue(material, out List<CombineInstance> same) == false)
                        pieces[material] = same = new List<CombineInstance>();
                    same.Add(new CombineInstance {
                        mesh = source, subMeshIndex = i,
                        transform = root.worldToLocalMatrix * renderer.transform.localToWorldMatrix
                    });
                }
            }

            CombineInstance[] parts = pieces.Values.Select(same => {
                var part = new Mesh { indexFormat = IndexFormat.UInt32 };
                part.CombineMeshes(same.ToArray(), true, true);
                return new CombineInstance { mesh = part };
            }).ToArray();
            whole.CombineMeshes(parts, false, false);
            whole.RecalculateBounds();
            EditorUtility.SetDirty(whole);
            return pieces.Keys.ToArray();
        }

        // A baked mesh keeps its asset, so whatever uses it stays linked. It is emptied and filled anew: with another mesh
        // copied over it the editor goes on drawing the old one.
        private static Mesh EmptyMeshAt(string path) {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null) {
                mesh = new Mesh();
                AssetDatabase.CreateAsset(mesh, path);
            }

            mesh.Clear();
            mesh.indexFormat = IndexFormat.UInt32;
            return mesh;
        }
    }
}
