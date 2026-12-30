using UnityEngine;

namespace Features.ExplosionModule.Contracts {
    // What an explosion's wave brings to a receiver when its front reaches it: where it went off, how fast it throws
    // things at the receiver's distance and how long a ragdoll it reaches lies limp (0: too far to knock down).
    public readonly struct ExplosionHit {
        public readonly Vector3 Center;
        public readonly float Speed;
        public readonly float UpwardShare;
        public readonly float KnockdownSeconds;
        // The wave pulls bodies in to the centre instead of throwing them away (the binding bomb).
        public readonly bool PullsIn;
        // How much of the speed turns bodies round the centre (about the world's up), on top of the push or the pull.
        public readonly float SwirlShare;

        public ExplosionHit(Vector3 center, float speed, float upwardShare, float knockdownSeconds, bool pullsIn = false,
                            float swirlShare = 0f) {
            PullsIn = pullsIn;
            SwirlShare = swirlShare;
            Center = center;
            Speed = speed;
            UpwardShare = upwardShare;
            KnockdownSeconds = knockdownSeconds;
        }

        public bool KnocksDown => KnockdownSeconds > 0f;

        // The velocity change the wave gives a body at this point: away from the centre, tipped up by the upward share;
        // straight in to the centre when the wave pulls in.
        public Vector3 VelocityAt(Vector3 point) {
            Vector3 away = point - Center;
            Vector3 outward = away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.up;
            Vector3 swirl = Vector3.Cross(Vector3.up, outward) * (Speed * SwirlShare);
            if (PullsIn)
                return -outward * Speed + swirl;

            Vector3 direction = (outward + Vector3.up * UpwardShare).normalized;
            return direction * Speed + swirl;
        }
    }
}
