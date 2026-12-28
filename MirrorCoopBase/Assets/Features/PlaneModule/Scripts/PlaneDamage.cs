using Features.DiveModule;
using Features.ExplosionModule;
using Features.PlayerLifeModule.Scripts;
using Features.ScreenShakeModule;
using Features.VfxModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // What a player's plane flies into. The pilot's peer flies it, so it finds the hits and tells the server, which breaks
    // the small rocks, counts what the wings take and kills the pilot who flew into something big. Once the pilot has left, the
    // server flies the plane and finds the hits itself. A lost wing is synced: every peer takes it off its own plane.
    // Without a wing the plane does not last: its time runs out and it blows up with whoever is still in it.
    public sealed class PlaneDamage : NetworkBehaviour {
        [SerializeField] private PlayerPlane _plane;
        [SerializeField] private EmptyPlane _empty;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private PlaneRam _ram;

        [SyncVar] private PlaneWingLoss _loss;

        private PlaneDamageSettings _settings;
        private IExplosionService _explosions;
        private IVfxService _vfx;
        private IScreenShakeService _screenShake;
        private PlaneWingHealth _health;
        private int _healthRide = -1;
        private PlaneVehicle _watched;
        private bool _isWatchedEmpty;

        // Flown by its pilot, or left by them and still flying.
        private PlaneVehicle Vehicle => _plane.Vehicle != null ? _plane.Vehicle : _empty.Vehicle;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, IExplosionService explosions, IVfxService vfx,
            IScreenShakeService screenShake) {
            _screenShake = screenShake;
            _settings = configuration.Damage;
            _explosions = explosions;
            _vfx = vfx;
            _health = new PlaneWingHealth(_settings, 1f);
        }

        private void OnDestroy() =>
            Watch(null, false);

        private void Update() {
            PlaneVehicle vehicle = Vehicle;
            bool isEmpty = vehicle != null && vehicle == _empty.Vehicle;
            if (vehicle != _watched || isEmpty != _isWatchedEmpty)
                Watch(vehicle, isEmpty);
            if (vehicle == null || _loss.Ride != _plane.RideNumber)
                return;

            if (_loss.Lost != vehicle.Wings.Lost)
                ShowLoss(vehicle, _loss.Lost & ~vehicle.Wings.Lost);
            vehicle.Wings.ShowWear(PlaneWingSides.Left, _loss.LeftWear / (float)byte.MaxValue, _settings);
            vehicle.Wings.ShowWear(PlaneWingSides.Right, _loss.RightWear / (float)byte.MaxValue, _settings);
            if (_loss.Lost != PlaneWingSides.None && isEmpty == false)
                RunOut(vehicle, (float)(_loss.BurstTime - NetworkTime.time));
        }

        // An empty plane has its own time (EmptyPlane).
        private void RunOut(PlaneVehicle vehicle, float secondsLeft) {
            vehicle.Pops.Step(secondsLeft);
            if (isServer && secondsLeft <= 0f)
                ServerCrash(vehicle.transform.position);
        }

        private void Watch(PlaneVehicle vehicle, bool isEmpty) {
            if (_watched != null)
                _watched.Touched -= OnTouched;

            _watched = vehicle;
            _isWatchedEmpty = isEmpty;
            if (vehicle != null && (isEmpty ? isServer : isOwned))
                vehicle.Touched += OnTouched;
        }

        private void ShowLoss(PlaneVehicle vehicle, PlaneWingSides lost) {
            if ((lost & PlaneWingSides.Left) != 0)
                PlayLoss(vehicle, PlaneWingSides.Left);
            if ((lost & PlaneWingSides.Right) != 0)
                PlayLoss(vehicle, PlaneWingSides.Right);

            vehicle.LoseWings(lost, VelocityOf(vehicle), _settings);
            if (isOwned)
                _screenShake.Shake(_settings.WingLossShake);
        }

        private void PlayLoss(PlaneVehicle vehicle, PlaneWingSides side) {
            if (_settings.WingLossEffect != null)
                _vfx.Play(_settings.WingLossEffect, vehicle.Wings.RootOf(side), vehicle.transform.rotation, _settings.WingLossEffectScale);
        }

        // The peer that flies it. A body that is not a rock (a player, an item, another plane) is only bumped into.
        private void OnTouched(PlaneContact contact) {
            DiveAsteroidHealth rock = contact.Other.GetComponentInParent<DiveAsteroidHealth>();
            if (rock == null && contact.Other.attachedRigidbody != null) {
                if (_isWatchedEmpty && contact.IsNew)
                    _empty.ServerBumped();
                return;
            }

            PlaneWingSides wing = _watched.Wings.WingOf(contact.Own);
            bool isSmall = rock != null && IsSmall(rock);
            if (_isWatchedEmpty == false && _ram.TryRam(_watched, contact, rock, isSmall))
                return;
            if (contact.IsNew == false)
                return;

            switch (PlaneHitRule.KindOf(isSmall, wing != PlaneWingSides.None, contact.DirectSpeed, _settings)) {
                case PlaneHitKind.Smash:
                    _watched.GoThrough(rock.GetComponentsInChildren<Collider>());
                    PlaneWingSides side = _watched.Wings.SideOf(contact.Point);
                    if (_isWatchedEmpty)
                        ServerSmash(rock, side);
                    else
                        CmdSmash(rock.netIdentity, side);
                    break;
                case PlaneHitKind.BreakWing:
                    _watched.GoOnWithout(contact.Own);
                    if (_isWatchedEmpty)
                        ServerLose(wing);
                    else
                        CmdBreakWing(wing);
                    break;
                case PlaneHitKind.Crash:
                    if (_isWatchedEmpty)
                        _empty.ServerBurst(contact.Point);
                    else
                        CmdCrash(contact.Point);
                    break;
                case PlaneHitKind.Scrape:
                    if (_isWatchedEmpty)
                        _empty.ServerBumped();
                    break;
            }
        }

        private bool IsSmall(DiveAsteroidHealth rock) =>
            PlaneHitRule.IsSmall(rock.transform.localScale.x, rock.IsUnbreakable, _settings);

        // The pilot may have left meanwhile: what their plane hit in flight still counts.
        [Command]
        private void CmdSmash(NetworkIdentity hit, PlaneWingSides side) {
            if (Vehicle != null && hit != null && hit.TryGetComponent(out DiveAsteroidHealth rock) && IsSmall(rock))
                ServerSmash(rock, side);
        }

        [Server]
        private void ServerSmash(DiveAsteroidHealth rock, PlaneWingSides side) {
            float size = rock.transform.localScale.x;
            if (rock.IsUnbreakable)
                Shove(rock);
            else
                rock.ServerDamage(rock.Health);

            if (_plane.Model.Ram.IsArmoured)
                return;

            TakeNewHealth();
            bool isGone = _health.Damage(side, size, NetworkTime.time);
            ServerSetLoss(isGone ? side : PlaneWingSides.None);
        }

        [Command]
        private void CmdBreakWing(PlaneWingSides side) {
            if (Vehicle != null)
                ServerLose(side);
        }

        // The pilot who got out in time lives: their ride is over by then.
        [Command]
        private void CmdCrash(Vector3 point) =>
            ServerCrash(point);

        [Server]
        private void ServerCrash(Vector3 point) {
            if (_plane.IsRideOn == false || _plane.Vehicle == null)
                return;

            _explosions.ServerExplode(point, _settings.CrashExplosion);
            _life.Damageable.ServerKill(DamageType.Crash);
            _plane.ServerCrash();
        }

        [Server]
        private void ServerLose(PlaneWingSides side) {
            TakeNewHealth();
            ServerSetLoss(side);
        }

        // None: no more wings are lost, only the wear is new.
        [Server]
        private void ServerSetLoss(PlaneWingSides side) {
            PlaneWingSides lost = _loss.Ride == _plane.RideNumber ? _loss.Lost : PlaneWingSides.None;
            // The second wing does not put it off.
            double burstTime = lost != PlaneWingSides.None ? _loss.BurstTime : NetworkTime.time + _settings.WingLossBurstSeconds;
            _loss = new PlaneWingLoss {
                Ride = _plane.RideNumber, Lost = lost | side, LeftWear = WearOf(PlaneWingSides.Left), RightWear = WearOf(PlaneWingSides.Right),
                BurstTime = burstTime
            };
        }

        private byte WearOf(PlaneWingSides side) =>
            (byte)Mathf.RoundToInt(_health.WornShare(side) * byte.MaxValue);

        [Server]
        private void Shove(DiveAsteroidHealth rock) {
            if (rock.TryGetComponent(out Rigidbody body) && body.isKinematic == false)
                body.linearVelocity = VelocityOf(Vehicle) * _settings.ShoveShare;
        }

        private Vector3 VelocityOf(PlaneVehicle vehicle) =>
            vehicle == _empty.Vehicle ? vehicle.FlyAwayVelocity : _plane.PlaneVelocity;

        // Every ride begins with a whole plane.
        private void TakeNewHealth() {
            if (_healthRide == _plane.RideNumber)
                return;

            _healthRide = _plane.RideNumber;
            _health.Restore(_plane.Model.WingHealth);
        }
    }
}
