using System;
using Features.TentacleModule.Scripts.Core;
using Features.WeaponModule.Contracts;
using Zenject;

namespace Features.TentacleModule.Scripts.Server {
    // Server: every tentacle as a weapon target, registered once as a source for the tentacles' id range.
    public sealed class TentacleWeaponTargetSystem : IWeaponTargetSource, IInitializable, IDisposable {
        private readonly IWeaponTargetRegistry _weaponTargetRegistry;
        private readonly TentacleWeaponTarget _tentacleWeaponTarget;

        public TentacleWeaponTargetSystem(IWeaponTargetRegistry weaponTargetRegistry, TentacleWeaponTarget tentacleWeaponTarget) {
            _weaponTargetRegistry = weaponTargetRegistry;
            _tentacleWeaponTarget = tentacleWeaponTarget;
        }

        public void Initialize() =>
            _weaponTargetRegistry.RegisterSource(this);

        public void Dispose() =>
            _weaponTargetRegistry.UnregisterSource(this);

        public bool TryGetTarget(ulong targetId, out IWeaponTarget target) {
            target = null;
            if (!TentacleTargetIds.TryUnpack(targetId, out int id))
                return false;

            _tentacleWeaponTarget.AimAt(id);
            target = _tentacleWeaponTarget;
            return true;
        }
    }
}
