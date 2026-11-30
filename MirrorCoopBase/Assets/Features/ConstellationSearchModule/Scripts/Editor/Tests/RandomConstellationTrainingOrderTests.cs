using System.Collections.Generic;
using System.Linq;
using Features.ConstellationSearchModule.Scripts.Training;
using NUnit.Framework;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // Every constellation comes exactly once, and courses do not all have the same order.
    public sealed class RandomConstellationTrainingOrderTests {
        private const int COUNT = 17;
        private const int COURSES = 20;
        private const int SEED = 12345;

        private readonly List<int> _order = new();

        private Random.State _randomState;

        [SetUp]
        public void SetUp() {
            _randomState = Random.state;
            Random.InitState(SEED);
        }

        [TearDown]
        public void TearDown() =>
            Random.state = _randomState;

        [Test]
        public void EachConstellationComesOnceInEveryCourse() {
            RandomConstellationTrainingOrder order = new();
            for (int i = 0; i < COURSES; i++) {
                order.Fill(_order, COUNT);

                CollectionAssert.AreEquivalent(Enumerable.Range(0, COUNT), _order);
            }
        }

        [Test]
        public void TheOrderAndItsFirstConstellationChangeBetweenCourses() {
            RandomConstellationTrainingOrder order = new();
            HashSet<string> orders = new();
            HashSet<int> firsts = new();
            for (int i = 0; i < COURSES; i++) {
                order.Fill(_order, COUNT);
                orders.Add(string.Join(",", _order));
                firsts.Add(_order[0]);
            }

            Assert.AreEqual(COURSES, orders.Count);
            Assert.Greater(firsts.Count, 1);
        }

        [Test]
        public void AnEmptyCatalogGivesAnEmptyOrder() {
            _order.Add(1);

            new RandomConstellationTrainingOrder().Fill(_order, 0);

            Assert.IsEmpty(_order);
        }
    }
}
