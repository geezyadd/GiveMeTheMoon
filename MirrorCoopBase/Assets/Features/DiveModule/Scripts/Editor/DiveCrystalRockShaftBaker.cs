using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor {
    // Bakes the crystal rocks' light shaft meshes: spreads shafts over the parts of each rock its emission map lights.
    // Run it again when the rocks' models or emission maps change. CrystalLightShaft.shader says what a vertex carries.
    public static class DiveCrystalRockShaftBaker {
        private const string PREFAB_PATH = "Assets/Features/DiveModule/GameResources/Prefabs/DiveCrystalRock_T{0}.prefab";
        private const string MESH_PATH = "Assets/Features/DiveModule/GameResources/Meshes/CrystalRock_T{0}_Shafts.asset";
        private const int TIERS = 5;
        private const int SAMPLES = 60000;
        // The emission a spot needs to give light (the brighter of its channels, 0 to 1).
        private const float LEAST_EMISSION = 0.2f;
        // The least distance between two shafts, as a share of the rock's width.
        private const float SPACING = 0.06f;
        // How much a shaft leans from its face toward straight out of the rock, so a nest's shafts do not cross.
        private const float OUTWARD_LEAN = 0.8f;
        private const float LEAST_LENGTH_SHARE = 0.5f;

        [MenuItem("Tools/Dive/Bake crystal rock shafts")]
        public static void BakeAll() {
            for (int tier = 0; tier < TIERS; tier++)
                Bake(tier);
            AssetDatabase.SaveAssets();
        }

        private static void Bake(int tier) {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(string.Format(PREFAB_PATH, tier));
            Transform rock = prefab.transform.Find("Rock");
            Texture emission = rock.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_EmissionMap");
            Texture2D readable = ReadableCopy(emission);
            var mesh = new Mesh { name = $"CrystalRock_T{tier}_Shafts" };
            Fill(mesh, PickShafts(rock, rock.GetComponent<MeshFilter>().sharedMesh, readable, tier));
            Object.DestroyImmediate(readable);

            string path = string.Format(MESH_PATH, tier);
            var baked = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (baked == null) {
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }
            // Kept as the same asset, so the prefab's reference stays.
            EditorUtility.CopySerialized(mesh, baked);
            Object.DestroyImmediate(mesh);
        }

        // Random spots over the surface (by area), kept where the map is lit and no other shaft stands near. In the
        // prefab root's space, where the rock is 1 m wide.
        private static List<Ray> PickShafts(Transform rock, Mesh mesh, Texture2D emission, int seed) {
            Matrix4x4 toRoot = Matrix4x4.TRS(rock.localPosition, rock.localRotation, rock.localScale);
            Vector3[] vertices = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            int[] triangles = mesh.triangles;
            float[] areas = new float[triangles.Length / 3];
            float total = 0f;
            for (int i = 0; i < areas.Length; i++) {
                Vector3 corner = vertices[triangles[i * 3]];
                total += Vector3.Cross(vertices[triangles[i * 3 + 1]] - corner, vertices[triangles[i * 3 + 2]] - corner)
                    .magnitude;
                areas[i] = total;
            }

            var random = new System.Random(seed);
            var shafts = new List<Ray>();
            for (int sample = 0; sample < SAMPLES; sample++) {
                int face = System.Array.BinarySearch(areas, (float)random.NextDouble() * total);
                face = Mathf.Min(face < 0 ? ~face : face, areas.Length - 1) * 3;
                float second = Mathf.Sqrt((float)random.NextDouble());
                float third = second * (float)random.NextDouble();
                var weights = new Vector3(1f - second, second - third, third);

                Vector2 uv = Blend(uvs[triangles[face]], uvs[triangles[face + 1]], uvs[triangles[face + 2]], weights);
                if (emission.GetPixelBilinear(uv.x, uv.y).maxColorComponent < LEAST_EMISSION)
                    continue;

                Vector3 a = toRoot.MultiplyPoint3x4(vertices[triangles[face]]);
                Vector3 b = toRoot.MultiplyPoint3x4(vertices[triangles[face + 1]]);
                Vector3 c = toRoot.MultiplyPoint3x4(vertices[triangles[face + 2]]);
                Vector3 point = Blend(a, b, c, weights);
                if (shafts.Exists(shaft => (shaft.origin - point).sqrMagnitude < SPACING * SPACING))
                    continue;

                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                shafts.Add(new Ray(point, normal + point.normalized * OUTWARD_LEAN));
            }

            return shafts;
        }

        private static void Fill(Mesh mesh, List<Ray> shafts) {
            var random = new System.Random(shafts.Count);
            var roots = new List<Vector3>();
            var axes = new List<Vector3>();
            var sides = new List<Vector4>();
            var uvs = new List<Vector2>();
            var starts = new List<Vector2>();
            var triangles = new List<int>();
            foreach (Ray shaft in shafts) {
                var data = new Vector2((float)random.NextDouble(),
                    Mathf.Lerp(LEAST_LENGTH_SHARE, 1f, (float)random.NextDouble()));
                Quaternion turn = Quaternion.LookRotation(shaft.direction) *
                    Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 90f);
                for (int side = 0; side < 4; side++) {
                    Vector3 direction = turn * Quaternion.Euler(0f, 0f, side * 90f) * Vector3.right;
                    int first = roots.Count;
                    for (int corner = 0; corner < 4; corner++) {
                        roots.Add(shaft.origin);
                        axes.Add(shaft.direction);
                        sides.Add(new Vector4(direction.x, direction.y, direction.z, 1f));
                        uvs.Add(new Vector2(corner % 2, corner / 2));
                        starts.Add(data);
                    }
                    triangles.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
                }
            }

            mesh.SetVertices(roots);
            mesh.SetNormals(axes);
            mesh.SetTangents(sides);
            mesh.SetUVs(0, uvs);
            mesh.SetUVs(1, starts);
            mesh.SetTriangles(triangles, 0);
            // The shader stretches the shafts out of their roots: room for the shafts of a vein about to open.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 4f);
        }

        private static Vector3 Blend(Vector3 a, Vector3 b, Vector3 c, Vector3 weights) =>
            a * weights.x + b * weights.y + c * weights.z;

        // The map itself is not readable; drawn into a render texture it is.
        private static Texture2D ReadableCopy(Texture source) {
            RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, target);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
            copy.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            return copy;
        }
    }
}
