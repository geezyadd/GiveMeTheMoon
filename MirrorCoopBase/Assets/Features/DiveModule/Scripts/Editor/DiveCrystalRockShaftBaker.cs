using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor {
    // Bakes the crystal rocks' light shaft meshes: spreads shafts along the cracks each rock opens as it is damaged. Run it
    // again when the rocks' models or crack map change. CrystalLightShaft.shader says what a vertex carries.
    public static class DiveCrystalRockShaftBaker {
        private const string PREFAB_PATH = "Assets/Features/DiveModule/GameResources/Prefabs/DiveCrystalRock_{0}.prefab";
        private const string MESH_PATH = "Assets/Features/DiveModule/GameResources/Meshes/Geology/Geology_{0}_Shafts.asset";
        private const int SAMPLES = 60000;
        // How deep a crack has to be in the map to give light, 0 to 1.
        private const float LEAST_DEPTH = 0.55f;
        // How much a shaft leans from its face toward straight out of the rock, so neighbours do not cross.
        private const float OUTWARD_LEAN = 0.8f;
        private const float LEAST_LENGTH_SHARE = 0.5f;

        // The class and the least distance between two of its shafts, as a share of the rock's width: a bigger rock has more
        // cracks and its shafts are smaller against it.
        private static readonly (string Name, float Spacing)[] ROCKS = {
            ("Seed", 0.11f), ("T0", 0.1f), ("T1", 0.09f), ("T2", 0.075f), ("T3", 0.065f), ("T4", 0.055f), ("T5", 0.05f)
        };

        [MenuItem("Tools/Dive/Bake crystal rock shafts")]
        public static void BakeAll() {
            for (int i = 0; i < ROCKS.Length; i++)
                Bake(ROCKS[i].Name, ROCKS[i].Spacing, i);
            AssetDatabase.SaveAssets();
        }

        private static void Bake(string rockClass, float spacing, int seed) {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(string.Format(PREFAB_PATH, rockClass));
            Transform rock = prefab.transform.Find("Rock");
            Material stone = rock.GetComponent<MeshRenderer>().sharedMaterial;
            Texture2D cracks = ReadableCopy(stone.GetTexture("_SF06C"));
            var mesh = new Mesh { name = $"Geology_{rockClass}_Shafts" };
            Fill(mesh, PickShafts(rock, rock.GetComponent<MeshFilter>().sharedMesh, cracks, stone.GetVector("_Tier"), spacing, seed));
            Object.DestroyImmediate(cracks);

            string path = string.Format(MESH_PATH, rockClass);
            var baked = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (baked == null) {
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }
            // Kept as the same asset, so the prefab's reference stays.
            EditorUtility.CopySerialized(mesh, baked);
            Object.DestroyImmediate(mesh);
        }

        // Random spots over the surface (by area), kept where a crack opens and no other shaft stands near. In the prefab
        // root's space, where the rock is 1 m wide.
        private static List<Shaft> PickShafts(Transform rock, Mesh mesh, Texture2D cracks, Vector4 tier, float spacing, int seed) {
            Matrix4x4 toRoot = Matrix4x4.TRS(rock.localPosition, rock.localRotation, rock.localScale);
            Vector3[] vertices = mesh.vertices;
            Color[] colors = mesh.colors;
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
            var shafts = new List<Shaft>();
            for (int sample = 0; sample < SAMPLES; sample++) {
                int face = System.Array.BinarySearch(areas, (float)random.NextDouble() * total);
                face = Mathf.Min(face < 0 ? ~face : face, areas.Length - 1) * 3;
                float second = Mathf.Sqrt((float)random.NextDouble());
                float third = second * (float)random.NextDouble();
                var weights = new Vector3(1f - second, second - third, third);
                Vector3 a = vertices[triangles[face]];
                Vector3 b = vertices[triangles[face + 1]];
                Vector3 c = vertices[triangles[face + 2]];
                Vector3 onMesh = a * weights.x + b * weights.y + c * weights.z;
                Color color = colors[triangles[face]] * weights.x + colors[triangles[face + 1]] * weights.y
                    + colors[triangles[face + 2]] * weights.z;

                // Red opens first, green later.
                Color depth = CrackAt(cracks, onMesh, color, tier);
                bool isEarly = depth.r > LEAST_DEPTH;
                if (isEarly == false && depth.g < LEAST_DEPTH)
                    continue;

                Vector3 point = toRoot.MultiplyPoint3x4(onMesh);
                if (shafts.Exists(shaft => (shaft.Ray.origin - point).sqrMagnitude < spacing * spacing))
                    continue;

                Vector3 normal = toRoot.MultiplyVector(Vector3.Cross(b - a, c - a)).normalized;
                float start = (isEarly ? 0.2f : 0.6f) + 0.4f * (float)random.NextDouble();
                shafts.Add(new Shaft(new Ray(point, normal + point.normalized * OUTWARD_LEAN), start));
            }

            return shafts;
        }

        // The crack map as GeologyRock.shader lays it on the stone (CrackDepthAt).
        private static Color CrackAt(Texture2D cracks, Vector3 point, Color color, Vector4 tier) {
            Vector3 at = new Vector3(point.x, point.z, point.y) * (tier.y * 0.364f);
            var weights = new Vector3(color.r, color.g, 0.5f) * 4f;
            float greatest = Mathf.Max(weights.x, weights.y, weights.z);
            Color first = cracks.GetPixelBilinear(at.y + 0.25517359f, at.z + 0.73992574f);
            Color second = cracks.GetPixelBilinear(at.z + 0.11873851f, at.x + 0.73151439f);
            Color third = cracks.GetPixelBilinear(at.x + 0.36479276f, at.y + 0.67211246f);
            float Deepest(int channel) => Mathf.Max(first[channel] - (greatest - weights.x) * 2.5f,
                second[channel] - (greatest - weights.y) * 2.5f, third[channel] - (greatest - weights.z) * 2.5f);
            // No cracks where the crystals sit.
            float isStone = Vector2.Distance(new Vector2(color.b, color.a), new Vector2(0.5f, 0.5f)) > 0.0229f ? 1f : 0f;
            return new Color(Deepest(0) * isStone, Deepest(1) * isStone, 0f);
        }

        private static void Fill(Mesh mesh, List<Shaft> shafts) {
            var random = new System.Random(shafts.Count);
            var roots = new List<Vector3>();
            var axes = new List<Vector3>();
            var sides = new List<Vector4>();
            var uvs = new List<Vector2>();
            var starts = new List<Vector2>();
            var triangles = new List<int>();
            foreach (Shaft picked in shafts) {
                Ray shaft = picked.Ray;
                var data = new Vector2(picked.Start,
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
            // The shader stretches the shafts out of their roots: room for the longest.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2.5f);
        }

        // The map itself is not readable; drawn into a render texture it is.
        private static Texture2D ReadableCopy(Texture source) {
            RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Linear);
            Graphics.Blit(source, target);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
            copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
            copy.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            return copy;
        }

        private readonly struct Shaft {
            public readonly Ray Ray;
            // The glow it comes out at.
            public readonly float Start;

            public Shaft(Ray ray, float start) {
                Ray = ray;
                Start = start;
            }
        }
    }
}
