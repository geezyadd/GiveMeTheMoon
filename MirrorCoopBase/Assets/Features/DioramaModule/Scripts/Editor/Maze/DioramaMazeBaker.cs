using System.IO;
using Features.DioramaModule.Editor.Cube;
using Features.DioramaModule.Maze;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Maze {
    // Bakes the maze's meshes and its body: the floor, what always stands and every wall that can stand, in the layout's
    // order. Needs the cube's materials.
    public static class DioramaMazeBaker {
        public const string FOLDER = "Assets/Features/DioramaModule/GameResources/Maze";
        public const string WALLS = "Walls";

        // Higher than a jump.
        private const float COLLIDER_HEIGHT = 12f;
        private const int SEED = 11;
        private const int ROCKS = 36;

        [MenuItem("Tools/Diorama/Bake maze")]
        public static void Bake() {
            Directory.CreateDirectory(FOLDER);
            AssetDatabase.Refresh();
            Material plates = GetCubeMaterial("ToyPlates");
            Mesh wall = ToyAssets.SaveMesh(FOLDER, DioramaMazeBlocks.BuildWall());
            Mesh floor = ToyAssets.SaveMesh(FOLDER, DioramaMazeBlocks.BuildFloor());
            Mesh frame = ToyAssets.SaveMesh(FOLDER, DioramaMazeBlocks.BuildFrame());

            ToyAssets.Save($"{FOLDER}/DioramaMazeBody.prefab", root => {
                ToyAssets.AddMesh(root.transform, floor, plates);
                ToyAssets.AddMesh(root.transform, frame, plates);
                AddFixedColliders(root);
                AddWalls(root.transform, wall, plates);
                AddRocks(root.transform);
            });
            AssetDatabase.SaveAssets();
        }

        private static void AddFixedColliders(GameObject root) {
            float half = DioramaMazeBlocks.HALF;
            var floor = root.AddComponent<BoxCollider>();
            floor.center = Vector3.down * 0.5f;
            floor.size = new Vector3(half * 2f, 1f, half * 2f);
            for (int side = 0; side < 4; side++) {
                bool isAlongZ = side % 2 == 0;
                float sign = side < 2 ? 1f : -1f;
                var outer = root.AddComponent<BoxCollider>();
                outer.center = new Vector3(isAlongZ ? half * sign : 0f, COLLIDER_HEIGHT * 0.5f, isAlongZ ? 0f : half * sign);
                outer.size = new Vector3(isAlongZ ? DioramaMazeBlocks.WALL_WIDTH : half * 2f, COLLIDER_HEIGHT,
                    isAlongZ ? half * 2f : DioramaMazeBlocks.WALL_WIDTH);
            }

            for (int y = 1; y < DioramaMazeLayout.SIZE; y++)
                for (int x = 1; x < DioramaMazeLayout.SIZE; x++) {
                    var post = root.AddComponent<BoxCollider>();
                    post.center = DioramaMazeBlocks.GetCorner(x, y) + Vector3.up * (COLLIDER_HEIGHT * 0.5f);
                    post.size = new Vector3(DioramaMazeBlocks.WALL_WIDTH, COLLIDER_HEIGHT, DioramaMazeBlocks.WALL_WIDTH);
                }
        }

        private static void AddWalls(Transform root, Mesh mesh, Material plates) {
            Transform walls = ToyAssets.AddChild(root, WALLS);
            for (int i = 0; i < DioramaMazeLayout.WALLS; i++) {
                (Vector2Int cell, Vector2Int next) = DioramaMazeLayout.GetCells(i);
                Transform wall = ToyAssets.AddChild(walls, $"Wall{i}");
                wall.localPosition = DioramaMazeLayout.GetSpot((Vector2)(cell + next) * 0.5f);
                wall.localRotation = Quaternion.Euler(0f, next.x > cell.x ? 0f : 90f, 0f);
                ToyAssets.AddMesh(wall, mesh, plates);
                var solid = wall.gameObject.AddComponent<BoxCollider>();
                solid.center = Vector3.up * (COLLIDER_HEIGHT * 0.5f);
                solid.size = new Vector3(DioramaMazeBlocks.WALL_WIDTH, COLLIDER_HEIGHT, DioramaMazeLayout.CELL_METERS);
            }
        }

        // Round the rim, outside of the walls.
        private static void AddRocks(Transform root) {
            var rocks = new DioramaCubeRocks(GetCubeMaterial("ToyStone"), SEED);
            var random = new System.Random(SEED);
            Transform parent = ToyAssets.AddChild(root, "Rocks");
            for (int i = 0; i < ROCKS; i++) {
                Quaternion turn = Quaternion.Euler(0f, i * 90f, 0f);
                float along = Mathf.Lerp(-1f, 1f, (i / 4 + (float)random.NextDouble()) * 4f / ROCKS) * DioramaMazeBlocks.HALF;
                Transform rock = ToyAssets.AddChild(parent, $"Rock{i}");
                rock.localPosition = turn * new Vector3(DioramaMazeBlocks.HALF + 1.9f, -1.8f, along);
                rock.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
                rocks.AddRock(rock);
            }
        }

        private static Material GetCubeMaterial(string name) =>
            AssetDatabase.LoadAssetAtPath<Material>($"{DioramaCubeBaker.FOLDER}/{name}.mat");
    }
}
