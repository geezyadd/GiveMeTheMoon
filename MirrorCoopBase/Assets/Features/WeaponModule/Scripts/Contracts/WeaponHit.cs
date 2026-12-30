using Features.NetworkModelModule.Scripts;
using UnityEngine;

namespace Features.WeaponModule.Contracts {
    // One hit of one weapon on one target, as the server applies it. The target id is a plain value the target's own
    // module gives meaning to (a rock id, an enemy id), so targets do not need to know the weapon module.
    public readonly struct WeaponHit {
        public ulong TargetId { get; }
        public Vector3 Point { get; }
        public Vector3 Normal { get; }
        public float Damage { get; }
        public PlayerKey Shooter { get; }
        public string WeaponId { get; }
        // The least share of the target's whole durability this hit takes, for targets that count it; 0: none.
        public float DurabilityShare { get; }
        // The share of the damage the target's plain body takes, for targets with weak spots (a rock's veins); 1: all.
        public float PlainDamageShare { get; }
        // The air the shooter burns, seconds, when the durability share is what this hit takes.
        public float CrushAirSeconds { get; }
        // How many rocks the beam hops on to from this one (the laser's ricochet); 0: none.
        public int Ricochets { get; }
        // How many rocks around this one the beam hops on to at once, each the start of its own row of hops.
        public int RicochetBeams { get; }

        public WeaponHit(ulong targetId, Vector3 point, Vector3 normal, float damage, PlayerKey shooter, string weaponId,
            float durabilityShare = 0f, float plainDamageShare = 1f, float crushAirSeconds = 0f, int ricochets = 0, int ricochetBeams = 1) {
            RicochetBeams = ricochetBeams;
            Ricochets = ricochets;
            CrushAirSeconds = crushAirSeconds;
            PlainDamageShare = plainDamageShare;
            DurabilityShare = durabilityShare;
            TargetId = targetId;
            Point = point;
            Normal = normal;
            Damage = damage;
            Shooter = shooter;
            WeaponId = weaponId;
        }
    }
}
