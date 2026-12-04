using System;
using Features.MeteorModule.Scripts.Core;
using Features.WeaponModule.Contracts;
using Zenject;

namespace Features.MeteorModule.Scripts.Server {
    // Server: every meteor as a weapon target, registered once as a source for the meteors' id range.
    public sealed class MeteorWeaponTargetSystem : IWeaponTargetSource, IInitializable, IDisposable {
        private readonly IWeaponTargetRegistry _weaponTargetRegistry;
        private readonly MeteorWeaponTarget _meteorWeaponTarget;

        public MeteorWeaponTargetSystem(IWeaponTargetRegistry weaponTargetRegistry, MeteorWeaponTarget meteorWeaponTarget) {
            _weaponTargetRegistry = weaponTargetRegistry;
            _meteorWeaponTarget = meteorWeaponTarget;
        }

        public void Initialize() =>
            _weaponTargetRegistry.RegisterSource(this);

        public void Dispose() =>
            _weaponTargetRegistry.UnregisterSource(this);

        public bool TryGetTarget(ulong targetId, out IWeaponTarget target) {
            target = null;
            if (!MeteorTargetIds.TryUnpack(targetId, out int showerId, out int index))
                return false;

            _meteorWeaponTarget.AimAt(showerId, index);
            target = _meteorWeaponTarget;
            return true;
        }
    }
}
