using System.Collections.Generic;
using UnityEngine;

namespace Features.ExplosionModule {
    // How loud the next explosion sounds on this peer, by those that have just gone off, unless it is much nearer to
    // the ear than they are.
    public sealed class ExplosionCrowd {
        private readonly ExplosionCrowdSettings _settings;
        private readonly List<(float Time, float Distance)> _sounding = new();

        public ExplosionCrowd(ExplosionCrowdSettings settings) =>
            _settings = settings;

        // False: too many sound already, this one is not to be played.
        public bool TryJoin(float time, float distance, out float volume) {
            _sounding.RemoveAll(other => time - other.Time >= _settings.Seconds);
            int crowd = 0;
            foreach ((float _, float otherDistance) in _sounding)
                if (distance > otherDistance * _settings.NearerShare)
                    crowd++;

            volume = _settings.Volume * Mathf.Pow(_settings.NextShare, crowd);
            if (crowd >= _settings.Most)
                return false;

            _sounding.Add((time, distance));
            return true;
        }
    }
}
