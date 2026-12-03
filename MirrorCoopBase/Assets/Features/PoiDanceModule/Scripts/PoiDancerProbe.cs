using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.EmoteModule.Contracts;
using Features.PlayerLifeModule.Scripts;
using Features.PoiDanceModule.Core;
using UnityEngine;

namespace Features.PoiDanceModule {
    // Server: reads every player's body from the server's own copy of it (alive, knocked down, seated, drifting, where
    // it is) and their emote from the body packets (IEmotePlays: whether it is readable, whether it plays now, which
    // one), as the emote module already sends them; no command of its own.
    public sealed class PoiDancerProbe : IPoiDancerProbe {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly Dictionary<PlayerLifeBody, BodyParts> _parts = new();

        public PoiDancerProbe(IPlayerBodyRegistry playerBodyRegistry) =>
            _playerBodyRegistry = playerBodyRegistry;

        public void Observe(PoiDanceFloorArea floor, List<PoiDancer> dancers, List<Vector3> positions) {
            dancers.Clear();
            positions.Clear();
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null)
                    continue;

                BodyParts parts = ReadParts(body);
                Vector3 middle = parts.Movable.DrivenBody.Position;
                dancers.Add(Describe(body, parts, floor.Contains(middle)));
                positions.Add(middle);
            }
        }

        private static PoiDancer Describe(PlayerLifeBody body, BodyParts parts, bool isOnFloor) {
            CharacterMovableBase movable = parts.Movable;
            IEmotePlays emotes = parts.Emotes;
            bool isOnFeet = movable.IsKnockedDown == false && movable.IsHeld == false && movable.IsDrifting == false;
            return new PoiDancer(body.Key.Id ?? string.Empty, body.LifeState == PlayerLifeState.Alive, isOnFloor, isOnFeet,
                emotes.IsAvailable, emotes.IsEmoting, emotes.EmoteIndex);
        }

        private BodyParts ReadParts(PlayerLifeBody body) {
            if (_parts.TryGetValue(body, out BodyParts parts))
                return parts;

            parts = new BodyParts(body.GetComponent<CharacterMovableBase>(), body.GetComponent<IEmotePlays>());
            _parts.Add(body, parts);
            return parts;
        }

        private readonly struct BodyParts {
            public CharacterMovableBase Movable { get; }
            public IEmotePlays Emotes { get; }

            public BodyParts(CharacterMovableBase movable, IEmotePlays emotes) {
                Movable = movable;
                Emotes = emotes;
            }
        }
    }
}
