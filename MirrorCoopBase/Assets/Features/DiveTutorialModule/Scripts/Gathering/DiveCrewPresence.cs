using System;
using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;

namespace Features.DiveTutorialModule.Gathering {
    // Server: how much of the living crew is on a platform now, by the server's own bodies.
    public sealed class DiveCrewPresence : IDisposable {
        private readonly Dictionary<PlayerLifeBody, CharacterMovableBase> _movables = new();
        private readonly IPlayerBodyRegistry _bodyRegistry;
        private readonly OverboardArea _platform;
        private readonly DivePlatformPresence _presence;

        public int OnPlatform { get; private set; }
        public int Crew { get; private set; }
        // From the platform to the nearest of the crew, metres.
        public float NearestDistance { get; private set; } = float.PositiveInfinity;

        public DiveCrewPresence(IPlayerBodyRegistry bodyRegistry, OverboardArea platform, IShipOverboardRule overboardRule) {
            _bodyRegistry = bodyRegistry;
            _platform = platform;
            _presence = new DivePlatformPresence(platform, overboardRule);
            _bodyRegistry.OnServerBodyRemoved += Forget;
        }

        public void Dispose() =>
            _bodyRegistry.OnServerBodyRemoved -= Forget;

        public void Count() {
            Crew = 0;
            OnPlatform = 0;
            NearestDistance = float.PositiveInfinity;
            foreach (PlayerLifeBody body in _bodyRegistry.ServerBodies) {
                if (body == null || body.LifeState != PlayerLifeState.Alive)
                    continue;

                CharacterMovableBase movable = ReadMovable(body);
                Crew++;
                OnPlatform += _presence.IsOn(movable) ? 1 : 0;
                NearestDistance = Math.Min(NearestDistance, _platform.DistanceTo(movable.DrivenBody.Position));
            }
        }

        private CharacterMovableBase ReadMovable(PlayerLifeBody body) {
            if (_movables.TryGetValue(body, out CharacterMovableBase movable) == false) {
                movable = body.GetComponent<CharacterMovableBase>();
                _movables.Add(body, movable);
            }

            return movable;
        }

        private void Forget(PlayerLifeBody body) =>
            _movables.Remove(body);
    }
}
