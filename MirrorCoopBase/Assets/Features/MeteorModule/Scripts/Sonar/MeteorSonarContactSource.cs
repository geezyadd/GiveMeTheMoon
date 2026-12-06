using System.Collections.Generic;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.View;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Sonar {
    // The meteors this peer shows in flight, for a radar that shows threats (the tactical radar), where they are now.
    public sealed class MeteorSonarContactSource : ISonarLiveContactSource {
        private const string ID_PREFIX = "meteor:";

        private readonly MeteorShowerView _meteorShowerView;
        private readonly MeteorShowerConfiguration _configuration;
        private readonly List<(ulong Id, Vector3 Position, float Radius)> _flying = new();

        public MeteorSonarContactSource(MeteorShowerView meteorShowerView, MeteorShowerConfiguration configuration) {
            _meteorShowerView = meteorShowerView;
            _configuration = configuration;
        }

        public void CollectLiveContacts(Vector3 center, float radius, List<SonarContact> results) {
            if (_configuration.SonarKind == null)
                return;

            _flying.Clear();
            _meteorShowerView.CollectFlying(_flying);
            float radiusSquared = radius * radius;
            foreach ((ulong id, Vector3 position, float meteorRadius) in _flying) {
                Vector3 offset = position - center;
                offset.y = 0f;
                if (offset.sqrMagnitude <= radiusSquared)
                    results.Add(new SonarContact(ID_PREFIX + id, _configuration.SonarKind, position, meteorRadius));
            }
        }
    }
}
