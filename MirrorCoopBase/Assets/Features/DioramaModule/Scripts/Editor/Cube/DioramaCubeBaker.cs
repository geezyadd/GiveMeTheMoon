using System.IO;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // Bakes the cube with its rocks into meshes and prefabs. Run it again after a change of the numbers or the look: the
    // level's prefab holds the baked ones, so it changes with them.
    public static class DioramaCubeBaker {
        public const int SEED = 5;
        public const int ROLLS = 3;

        public const string FOLDER = "Assets/Features/DioramaModule/GameResources/Cube";

        private const string BODY = FOLDER + "/DioramaCubeBody.prefab";
        private const string ASTEROIDS = FOLDER + "/DioramaCubeAsteroids.prefab";
        private const string PALETTE = FOLDER + "/ToyPalette.png";
        private const float RAFT_SIZE = 3f;
        private const float RAFT_HEIGHT = 0.6f;
        // Higher than a jump.
        private const float WALL_HEIGHT = 9f;

        [MenuItem("Tools/Diorama/Bake cube maze")]
        public static void Bake() {
            Directory.CreateDirectory(FOLDER);
            Material plates = BakePlatesMaterial();
            var rocks = new DioramaCubeRocks(BakeStoneMaterial(), SEED);
            DioramaCubeMaze maze = DioramaCubeMaze.Create(SEED, ROLLS);

            ToyAssets.Save(BODY, root => {
                var body = root.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                root.AddComponent<BoxCollider>().size = Vector3.one * (DioramaCubePlates.HALF * 2f);
                ToyAssets.AddMesh(root.transform, ToyAssets.SaveMesh(FOLDER, DioramaCubePlates.BuildCube()), plates);
                for (int face = 0; face < DioramaCubeMaze.FACES; face++)
                    AddFace(root.transform, maze, face, rocks);
            });
            ToyAssets.Save(ASTEROIDS, root => rocks.AddAsteroids(root.transform, 22));

            ToyAssets.SaveMesh(FOLDER, DioramaCubePlates.BuildRaft(RAFT_SIZE, RAFT_HEIGHT));
            ToyAssets.SaveMesh(FOLDER, DioramaCubeSigns.BuildArrow());
            ToyAssets.SaveMesh(FOLDER, DioramaCubeSigns.BuildDrop());
            AssetDatabase.SaveAssets();
        }

        private static void AddFace(Transform cube, DioramaCubeMaze maze, int face, DioramaCubeRocks rocks) {
            Quaternion turn = DioramaCubeMaze.GetFaceTurn(face);
            Vector3 middle = turn * Vector3.up * DioramaCubePlates.HALF;
            Transform look = ToyAssets.AddChild(cube, $"Face{face}");
            look.SetLocalPositionAndRotation(middle, turn);
            Transform walls = ToyAssets.AddChild(cube, $"Walls{face}");
            walls.SetLocalPositionAndRotation(middle, turn);
            for (int y = 0; y < DioramaFaceMaze.SIZE; y++)
                for (int x = 0; x < DioramaFaceMaze.SIZE; x++) {
                    var cell = new Vector2Int(x, y);
                    if (maze.Faces[face].IsFree(cell))
                        continue;

                    Vector3 spot = DioramaCubePlates.GetSpot(cell);
                    var wall = walls.gameObject.AddComponent<BoxCollider>();
                    wall.center = spot + Vector3.up * (WALL_HEIGHT * 0.5f);
                    wall.size = new Vector3(DioramaCubePlates.CELL, WALL_HEIGHT, DioramaCubePlates.CELL);
                    Transform rock = ToyAssets.AddChild(look, $"Rock{x}{y}");
                    rock.localPosition = spot;
                    rocks.AddRock(rock);
                }

            if (face == maze.GoalFace)
                ToyAssets.AddChild(look, "GoalSpot").localPosition = DioramaCubePlates.GetSpot(maze.GoalCell);
        }

        private static Material BakePlatesMaterial() {
            Texture2D palette = ToyPalette.CreateTexture();
            File.WriteAllBytes(PALETTE, palette.EncodeToPNG());
            Object.DestroyImmediate(palette);
            AssetDatabase.ImportAsset(PALETTE);
            var importer = (TextureImporter)AssetImporter.GetAtPath(PALETTE);
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return GetMaterial("ToyPlates", 0.35f, material =>
                material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PALETTE)));
        }

        private static Material BakeStoneMaterial() =>
            GetMaterial("ToyStone", 0.15f, material => material.SetColor("_BaseColor", new Color(0.42f, 0.31f, 0.5f)));

        // One that is there keeps what was tuned in it.
        private static Material GetMaterial(string name, float smoothness, System.Action<Material> fill) {
            string path = $"{FOLDER}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetFloat("_Smoothness", smoothness);
            fill(material);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
