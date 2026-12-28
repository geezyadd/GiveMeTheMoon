using NUnit.Framework;

namespace Game.Connection.Editor.Tests {
    public sealed class SteamLaunchInviteTests {
        private const ulong LOBBY_ID = 109775240000000001;

        [Test]
        public void WhenSteamStartedGameForInvite_ThenLobbyIsFound() {
            Assert.That(SteamLaunchInvite.TryFind(new[] { "game.exe", "+connect_lobby", LOBBY_ID.ToString() }, out ulong lobbyId), Is.True);
            Assert.That(lobbyId, Is.EqualTo(LOBBY_ID));
        }

        [TestCase("game.exe")]
        [TestCase("game.exe", "+connect_lobby")]
        [TestCase("game.exe", "+connect_lobby", "0")]
        [TestCase("game.exe", "+connect_lobby", "friend")]
        public void WhenNoLobbyIsGiven_ThenNothingIsFound(params string[] arguments) =>
            Assert.That(SteamLaunchInvite.TryFind(arguments, out _), Is.False);
    }
}
