using System.Collections.Generic;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Features.MeteorModule.Scripts.Network;
using Mirror;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Server {
    // Server: the showers in flight. Starting one sends it to every peer; ending a meteor early (a hit, a kill) sends
    // that too. The flight itself is not sent: every peer computes it from the start.
    public sealed class MeteorShowerServer {
        private readonly MeteorShowerConfiguration _configuration;
        private readonly List<MeteorShower> _showers = new();
        private int _nextId = 1;

        public IReadOnlyList<MeteorShower> Showers => _showers;

        public MeteorShowerServer(MeteorShowerConfiguration configuration) =>
            _configuration = configuration;

        public MeteorShower Start(MeteorShowerPlan plan) {
            MeteorShower shower = new(_nextId++, plan.Direction, plan.WarningTime, plan.Meteors);
            for (int i = 0; i < shower.Count; i++)
                shower.SetHealth(i, _configuration.GetSize(shower.Meteors[i].Size).Health);

            _showers.Add(shower);
            NetworkServer.SendToAll(new MeteorShowerMessage {
                ShowerId = shower.Id, Direction = shower.Direction, WarningTime = shower.WarningTime, Meteors = shower.Meteors
            });
            return shower;
        }

        public bool TryGetFlying(int showerId, int index, double now, out MeteorShower shower) {
            for (int i = 0; i < _showers.Count; i++) {
                shower = _showers[i];
                if (shower.Id == showerId)
                    return index >= 0 && index < shower.Count && shower.IsFlying(index, now, _configuration.LifeSeconds);
            }

            shower = null;
            return false;
        }

        public void End(MeteorShower shower, int index, Vector3 point) {
            shower.End(index);
            NetworkServer.SendToAll(new MeteorEndMessage { ShowerId = shower.Id, Index = (ushort)index, Point = point });
        }

        public void RemoveDone(double now) =>
            _showers.RemoveAll(shower => shower.IsDone(now, _configuration.LifeSeconds));

        public void Clear() =>
            _showers.Clear();

        public void Shift(Vector3 delta) {
            for (int i = 0; i < _showers.Count; i++)
                _showers[i].Shift(delta);
        }
    }
}
