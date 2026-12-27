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
            Transform rock = ToyModels.AddModel(foot, GetRock(), _stone);
            rock.localRotation = Quaternion.Euler(0f, _random.Next(4) * 90f, 0f);
            ToyModels.Fill(rock, new Vector3(ROCK_WIDTH, Range(0.8f, 1f) * ROCK_HEIGHT, ROCK_WIDTH));

            int crystals = 2 + _random.Next(2);
            for (int i = 0; i < crystals; i++) {
                float angle = (i + Range(0f, 0.6f)) * 2f * Mathf.PI / crystals;
                Transform crystal = ToyModels.AddModel(foot, CRYSTALS + _random.Next(2, 6) + ".prefab", null);
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                crystal.localRotation = Quaternion.FromToRotation(Vector3.up, Vector3.up + outward * 0.6f);
                float size = Range(0.9f, 1.5f);
                ToyModels.Fit(crystal, Vector3.one * size);
                crystal.localPosition += outward * Range(1.05f, 1.25f);
            }
        }

        public void AddAsteroids(Transform parent, int count) {
            for (int i = 0; i < count; i++) {
                Transform asteroid = ToyModels.AddModel(parent, GetRock(), _stone);
                asteroid.localRotation = Quaternion.Euler(Range(0f, 360f), Range(0f, 360f), Range(0f, 360f));
                ToyModels.Fit(asteroid, Vector3.one * Range(1.5f, 5f));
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
    }
}
