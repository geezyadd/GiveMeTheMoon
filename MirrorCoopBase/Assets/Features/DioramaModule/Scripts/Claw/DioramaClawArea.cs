using System;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The inside of the machine, in the level's axes: the floor and the tower at its right end with the shelf on top.
    [Serializable]
    public sealed class DioramaClawArea {
        [Tooltip("Half the floor: along the machine and into its depth, metres.")]
        public Vector2 Half = new(7f, 5.5f);
        [Tooltip("The claw stays this far from the walls: as far as its open fingers reach.")]
        public float ClawMargin = 2f;
        [Tooltip("How far right it goes: over the shelf, where the finger next to the wall opens less.")]
        public float ClawRight = 5.6f;
        [Tooltip("The tower goes from here to the right end.")]
        public float TowerStart = 4.6f;
        [Tooltip("From where to where the tower stands in the depth.")]
        public Vector2 TowerDepth = new(-0.3f, 2.3f);
        [Tooltip("The claw does not go down nearer than this to the tower: as far as its narrow fingers reach.")]
        public float TowerMargin = 1.4f;

        public Vector2 FitClaw(Vector2 spot) =>
            Clamp(spot, ClawRight);

        // A toy stays on the floor's part left of the tower.
        public Vector2 FitToy(Vector2 spot) =>
            Clamp(spot, TowerStart - ClawMargin);

        // Whether the tower is in the way down.
        public bool IsAtTower(Vector2 spot) =>
            spot.x > TowerStart - TowerMargin && spot.y > TowerDepth.x - TowerMargin && spot.y < TowerDepth.y + TowerMargin;

        // How far it is to the wall from there, along one of the axes; the tower counts for who is down beside it.
        public float GetRoom(Vector2 spot, Vector2 direction, bool isDown) {
            if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x))
                return Half.y - spot.y * Mathf.Sign(direction.y);

            bool meetsTower = isDown && direction.x > 0f && spot.x < TowerStart && spot.y > TowerDepth.x && spot.y < TowerDepth.y;
            return (meetsTower ? TowerStart : Half.x) - spot.x * Mathf.Sign(direction.x);
        }

        private Vector2 Clamp(Vector2 spot, float right) =>
            new(Mathf.Clamp(spot.x, ClawMargin - Half.x, right), Mathf.Clamp(spot.y, ClawMargin - Half.y, Half.y - ClawMargin));
    }
}
