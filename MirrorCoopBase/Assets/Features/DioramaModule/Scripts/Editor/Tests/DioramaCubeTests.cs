using Features.DioramaModule.Cube;
using Features.DioramaModule.Editor.Cube;
using NUnit.Framework;
using UnityEngine;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaCubeTests {
        [Test]
        public void WhenTheCubeIsMade_ThenThePrizeTakesAsManyRollsAsAsked() {
            DioramaCubeMaze maze = DioramaCubeMaze.Create(DioramaCubeBaker.SEED, DioramaCubeBaker.ROLLS);
            int least = int.MaxValue;
            foreach (((int face, int side), int rolls) in DioramaCubeMaze.FindRolls(maze.Faces))
                if (face == maze.GoalFace && maze.Faces[face].Walk(side).ContainsKey(maze.GoalCell))
                    least = Mathf.Min(least, rolls);

            Assert.AreEqual(DioramaCubeBaker.ROLLS, least);
        }

        // The runtime rolls by the raft's side, the maze counts by faces: they must mean the same edge.
        [Test]
        public void WhenTheCubeRolls_ThenTheRaftStandsAtTheGateAcrossTheEdge() {
            for (int face = 0; face < DioramaCubeMaze.FACES; face++)
                for (int side = 0; side < DioramaCubeSides.COUNT; side++) {
                    var state = new DioramaCubeState {
                        Turn = Quaternion.Inverse(DioramaCubeMaze.GetFaceTurn(face)), Side = (DioramaCubeSide)side
                    };
                    DioramaCubeState rolled = state.Rolled();
                    (int next, int nextSide) = DioramaCubeMaze.GetAcross(face, side);
                    Quaternion turn = rolled.Turn * DioramaCubeMaze.GetFaceTurn(next);

                    Assert.Greater(Vector3.Dot(turn * Vector3.up, Vector3.up), 0.99f);
                    Assert.Greater(Vector3.Dot(turn * ((DioramaCubeSide)nextSide).Out(), rolled.Side.Out()), 0.99f);
                }
        }

        [Test]
        public void WhenTheCubeRollsFourTimes_ThenItLiesAsBefore() {
            var home = new DioramaCubeState { Turn = Quaternion.identity, Side = DioramaCubeSide.North };
            DioramaCubeState state = home;
            for (int i = 0; i < 4; i++) {
                state = state.Rolled();
                state = state.Moved(state.Side.Opposite());
            }

            Assert.IsTrue(state.HasTurnOf(home));
        }

        // The rocks at an edge are the farthest part of the cube.
        [Test]
        public void WhenTheCubeRolls_ThenItPassesUnderTheRaftAndTheRaftEndsAtTheOtherSide() {
            const float reach = 8.6f;
            const float raftBottom = 1.6f;
            var path = new DioramaCubePath();
            var from = new DioramaCubeState { Turn = Quaternion.identity, Side = DioramaCubeSide.East };
            DioramaCubeState to = from.Rolled();
            for (float share = 0f; share <= 1f; share += 0.02f) {
                float angle = Quaternion.Angle(from.Turn, path.GetTurn(from, to, share));
                if (angle > 1f && angle < 89f)
                    Assert.Greater((path.GetRaft(from, to, share) + Vector3.down * raftBottom).magnitude, reach, $"At {share}");
            }

            Assert.Less(Vector3.Distance(path.GetSpot(DioramaCubeSide.West), path.GetRaft(from, to, 1f)), 0.001f);
        }
    }
}
