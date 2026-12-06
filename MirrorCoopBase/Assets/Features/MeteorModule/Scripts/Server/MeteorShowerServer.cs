using System.Collections.Generic;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using Features.MeteorModule.Scripts.Network;
using Mirror;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Server {
    // Server: the showers in flight and their meteors still to launch. Starting a shower tells every peer how many
    // meteors it has; each meteor is aimed when its launch time comes (by the ship's pose and velocity then) and sent;
    // ending a meteor early (a hit, a kill) is sent too. The flight itself is not sent: every peer computes it.
    public sealed class MeteorShowerServer {
        private readonly MeteorShowerConfiguration _configuration;
        private readonly MeteorShowerPlanner _meteorShowerPlanner;
        private readonly List<MeteorShower> _showers = new();
        private readonly Dictionary<int, MeteorShot[]> _shots = new();
        private int _nextId = 1;

        public IReadOnlyList<MeteorShower> Showers => _showers;

        public MeteorShowerServer(MeteorShowerConfiguration configuration, MeteorShowerPlanner meteorShowerPlanner) {
            _configuration = configuration;
            _meteorShowerPlanner = meteorShowerPlanner;
        }

        public MeteorShower Start(MeteorShowerPlan plan, double now) {
            MeteorShower shower = new(_nextId++, plan.Shots.Length, now + _configuration.PendingSeconds);
            _showers.Add(shower);
            _shots[shower.Id] = plan.Shots;
            NetworkServer.SendToAll(new MeteorShowerMessage { ShowerId = shower.Id, Count = (ushort)shower.Count });
            return shower;
        }

        // Launches every meteor whose time came, aimed at the ship as it flies now (its helm's turn rate sets the flight).
        public void LaunchDue(double now, Vector3 shipPosition, Vector3 shipVelocity, float turnRateMultiplier) {
            for (int s = 0; s < _showers.Count; s++) {
                MeteorShower shower = _showers[s];
                MeteorShot[] shots = _shots[shower.Id];
                for (int i = 0; i < shower.Count; i++) {
                    if (shower.HasLaunch(i) || shower.IsOver(i) || shots[i].LaunchTime > now)
                        continue;

                    MeteorLaunch meteor = _meteorShowerPlanner.Aim(shots[i], shipPosition, shipVelocity, turnRateMultiplier);
                    shower.Launch(i, meteor);
                    shower.SetHealth(i, _configuration.GetSize(meteor.Size).Health);
                    NetworkServer.SendToAll(new MeteorLaunchMessage { ShowerId = shower.Id, Index = (ushort)i, Meteor = meteor });
                }
            }
        }

        // The ship is not flying: the meteors still to launch never will (peers drop them when their wait runs out).
        public void DropPending() {
            for (int s = 0; s < _showers.Count; s++) {
                MeteorShower shower = _showers[s];
                for (int i = 0; i < shower.Count; i++) {
                    if (!shower.HasLaunch(i))
                        shower.End(i);
                }
            }
        }

        // The director called the shower off: its meteors still to launch never will.
        public void DropPending(MeteorShower shower) {
            for (int i = 0; i < shower.Count; i++) {
                if (!shower.HasLaunch(i))
                    shower.End(i);
            }
        }

        public bool TryGetFlying(int showerId, int index, double now, out MeteorShower shower) {
            for (int i = 0; i < _showers.Count; i++) {
                shower = _showers[i];
                if (shower.Id == showerId)
                    return index >= 0 && index < shower.Count && shower.IsFlying(index, now, _configuration.FlightAfterAimSeconds);
            }

            shower = null;
            return false;
        }

        public void End(MeteorShower shower, int index, Vector3 point) {
            shower.End(index);
            NetworkServer.SendToAll(new MeteorEndMessage { ShowerId = shower.Id, Index = (ushort)index, Point = point });
        }

        public void RemoveDone(double now) {
            for (int i = _showers.Count - 1; i >= 0; i--) {
                if (!_showers[i].IsDone(now, _configuration.FlightAfterAimSeconds))
                    continue;

                _shots.Remove(_showers[i].Id);
                _showers.RemoveAt(i);
            }
        }

        public void Clear() {
            _showers.Clear();
            _shots.Clear();
        }

        public void Shift(Vector3 delta) {
            for (int i = 0; i < _showers.Count; i++)
                _showers[i].Shift(delta);
        }
    }
}
