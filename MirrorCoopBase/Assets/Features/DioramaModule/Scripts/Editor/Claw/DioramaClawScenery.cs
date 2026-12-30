using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // The island the machine stands on: violet rocks under it, below its body, with the green crystals of the cube's rocks. Only
    // looked at, nobody gets there.
    public static class DioramaClawScenery {
        private const string ROCKS = "Assets/Global/Packages/PolyOne/Rocks Stylized/Prefabs/SM_Rocks_";
        private const string CRYSTALS = "Assets/Global/Packages/PLX/LivingCrystal01/PLX_Crystal_C";

        // Which rock, the middle of its foot, its size, its turn.
        private static readonly (string rock, Vector3 foot, Vector3 size, float turn)[] STONES = {
            ("05", new(0f, -11.6f, 1f), new(25f, 7.6f, 17f), 0f),
            ("07", new(-10.6f, -9.4f, -3.5f), new(6.4f, 5f, 6f), 20f),
            ("02", new(-13f, -10f, 2.5f), new(5.4f, 7.6f, 6f), 60f),
            ("03", new(11.2f, -9.6f, -3.6f), new(6.2f, 4.8f, 6f), 200f),
            ("01", new(13.4f, -10f, 3f), new(5.6f, 6.8f, 6f), 140f)
        };

        // Which crystal, where on the rocks the watcher sees it (along the machine and up), its size.
        private static readonly (int crystal, Vector2 seen, float size)[] GEMS = {
            (3, new(-11.4f, -6.2f), 2.2f), (4, new(-9.6f, -6.6f), 1.5f), (2, new(-13.2f, -4.4f), 1.8f),
            (4, new(11.6f, -6.4f), 2.2f), (5, new(10f, -6.9f), 1.4f), (3, new(13.8f, -4.8f), 1.7f)
        };

        public static void Add(Transform parent, Material stone) {
            foreach ((string rock, Vector3 foot, Vector3 size, float turn) in STONES) {
                Transform place = ToyAssets.AddChild(parent, "Stone");
                place.localPosition = foot;
                Transform turned = ToyAssets.AddChild(place, "Turned");
                ToyModels.AddModel(turned, ROCKS + rock + ".prefab", stone).localRotation = Quaternion.Euler(0f, turn, 0f);
                ToyModels.Stretch(turned, size);
            }

            foreach (MeshFilter part in parent.GetComponentsInChildren<MeshFilter>())
                part.gameObject.AddComponent<MeshCollider>();
            Physics.SyncTransforms();
            foreach ((int crystal, Vector2 seen, float size) in GEMS)
                AddGem(parent, crystal, seen, size);
            foreach (MeshCollider solid in parent.GetComponentsInChildren<MeshCollider>())
                Object.DestroyImmediate(solid);
        }

        // Grows out of the rock that is seen there, up and toward the watcher.
        private static void AddGem(Transform parent, int crystal, Vector2 seen, float size) {
            const float FAR = 40f;
            if (Physics.Raycast(new Vector3(seen.x, seen.y, -FAR), Vector3.forward, out RaycastHit hit, FAR * 2f) == false)
                throw new System.InvalidOperationException($"No rock for a crystal at {seen}.");

            Transform place = ToyAssets.AddChild(parent, "Gem");
            Vector3 up = (hit.normal + Vector3.up).normalized;
            place.SetLocalPositionAndRotation(hit.point - up * size * 0.18f, Quaternion.FromToRotation(Vector3.up, up));
            ToyModels.Fit(ToyModels.AddModel(place, CRYSTALS + crystal + ".prefab", null), Vector3.one * size);
        }
    }
}
