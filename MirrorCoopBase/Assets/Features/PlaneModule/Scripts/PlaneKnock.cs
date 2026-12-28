using System.Collections.Generic;
using Features.DiveModule;
using Features.VfxModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // An armoured plane knocks loose things that cannot be broken out of its way and flies on. The pilot's peer decides it
    // and shows it at once; the server moves the thing for everyone.
    public sealed class PlaneKnock : NetworkBehaviour {
        private sealed class Knocked {
            public Collider[] Colliders;
            public PlaneVehicle Vehicle;
            public float Until;
        }

        [SerializeField] private PlayerPlane _plane;

        // The plane flies through these for now, so they do not hold it up.
        private readonly Dictionary<DiveAsteroidHealth, Knocked> _knocked = new();
        private readonly List<DiveAsteroidHealth> _over = new();

        private IVfxService _vfx;

        private PlaneKnockSettings Settings => _plane.Model.Ram.Knock;

        [Inject]
        private void InjectDependencies(IVfxService vfx) =>
            _vfx = vfx;

        private void FixedUpdate() {
            foreach (KeyValuePair<DiveAsteroidHealth, Knocked> pair in _knocked)
                if (Time.time >= pair.Value.Until)
                    _over.Add(pair.Key);

            foreach (DiveAsteroidHealth rock in _over) {
                Knocked knocked = _knocked[rock];
                if (rock != null && knocked.Vehicle != null)
                    knocked.Vehicle.SetTouches(knocked.Colliders, true);
                _knocked.Remove(rock);
            }

            _over.Clear();
        }

        // The pilot's peer. False: it is already flying off.
        public bool TryKnock(PlaneVehicle vehicle, DiveAsteroidHealth rock, Vector3 point, Vector3 velocity) {
            if (_knocked.ContainsKey(rock))
                return false;

            Collider[] colliders = rock.GetComponentsInChildren<Collider>();
            vehicle.GoThrough(colliders);
            _knocked.Add(rock, new Knocked { Colliders = colliders, Vehicle = vehicle, Until = Time.time + Settings.UntouchedSeconds });
            Transform plane = vehicle.transform;
            var motion = new PlaneKnockMotion(velocity, rock.transform.position - plane.position, plane.right, Settings);
            PlayEffect(point, rock.transform.localScale.x);
            if (isServer == false)
                rock.Sync.ShowPushed(motion.Velocity, motion.Spin);
            CmdKnock(rock.netIdentity, point, motion.Velocity, motion.Spin, NetworkTime.time);
            return true;
        }

        // The pilot may have left meanwhile: what their plane hit in flight still counts.
        [Command]
        private void CmdKnock(NetworkIdentity hit, Vector3 point, Vector3 velocity, Vector3 spin, double time) {
            if (_plane.Model.Ram.IsArmoured == false || hit == null || hit.TryGetComponent(out DiveAsteroidHealth rock) == false
                || rock.IsUnbreakable == false || rock.transform.localScale.x > Settings.MaxSize)
                return;

            float fastest = _plane.Model.Flight.BoostSpeed * (Settings.AheadShare + Settings.SideShare);
            rock.Rest.ServerKeepAwake(Settings.UntouchedSeconds);
            rock.Asteroid.ServerPush(Vector3.ClampMagnitude(velocity, fastest), spin, (float)(NetworkTime.localTime - time));
            RpcShowEffect(point, rock.transform.localScale.x);
        }

        [ClientRpc(includeOwner = false)]
        private void RpcShowEffect(Vector3 point, float size) =>
            PlayEffect(point, size);

        private void PlayEffect(Vector3 point, float size) {
            if (Settings.Effect != null)
                _vfx.Play(Settings.Effect, point, Quaternion.identity, size * Settings.EffectScalePerMeter);
        }
    }
}
