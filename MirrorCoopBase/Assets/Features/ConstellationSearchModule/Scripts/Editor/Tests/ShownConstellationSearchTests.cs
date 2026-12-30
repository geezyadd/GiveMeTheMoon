using Features.ConstellationSearchModule.Data;
using NUnit.Framework;

namespace Features.ConstellationSearchModule.Editor.Tests {
    public sealed class ShownConstellationSearchTests {
        [Test]
        public void ThePlayersOwnSearchGoesBeforeTheSharedOneUntilItIsCleared() {
            FakeSearchModel shared = new();
            shared.Set("shared", ConstellationSearchPhase.Searching);
            ShownConstellationSearch shown = new(shared);
            int changes = 0;
            shown.OnChanged += () => changes++;

            shown.SetOwn("own", ConstellationSearchPhase.Found);
            shared.Set("other", ConstellationSearchPhase.Searching);
            Assert.AreEqual("own", shown.ConstellationId);
            Assert.AreEqual(ConstellationSearchPhase.Found, shown.Phase);
            Assert.AreEqual(1, changes);

            shown.ClearOwn();
            Assert.AreEqual("other", shown.ConstellationId);
            Assert.AreEqual(2, changes);
        }
    }
}
