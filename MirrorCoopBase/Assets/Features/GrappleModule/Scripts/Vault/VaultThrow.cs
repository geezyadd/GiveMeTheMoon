using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.GrappleModule {
    // Whether a body flying up beside a platform's edge can be let go into a jump over it already: an arc from its own
    // speed to the floor behind the edge that passes the edge high enough and hits nothing.
    public sealed class VaultThrow {
        private const int Samples = 16;
        // The arc has to be over the edge from this far outside it to this far inside, metres.
        private const float EdgeOutside = 0.7f;
        private const float EdgeInside = 1f;
        // How much higher than standing it passes there, metres.
        private const float EdgeHeight = 0.5f;
        // Only from this close to the way up outside the edge, metres.
        private const float StartSlack = 1.5f;
        // Flying faster than this along the edge, the body first follows the way round: the jump would have to turn it back.
        private const float MaxSideSpeed = 9f;
        // A jump that would come in over the floor faster than this waits: the body is too slow or too far yet.
        private const float MaxTouchSpeed = 14f;
        private const float BodyRadius = 0.6f;

        private readonly GrappleConfiguration _configuration;
        private readonly FloorLandingConfiguration _landing;

        public VaultThrow(GrappleConfiguration configuration, FloorLandingConfiguration landing) {
            _configuration = configuration;
            _landing = landing;
        }

        public bool TryPlan(VaultEdge edge, Vector3 position, Vector3 velocity, out FloorThrow arc) {
            Vector3 touch = edge.At(_configuration.VaultLandingInset, _landing.StandHeight);
            float way = Vector3.Dot(touch - position, edge.Inward);
            float inwardSpeed = Vector3.Dot(velocity, edge.Inward);
            float seconds = 2f * way / Mathf.Max(inwardSpeed + _configuration.VaultLandingSpeed, 1f);
            arc = new FloorThrow(touch, Mathf.Clamp(seconds, _landing.FlipMinSeconds, _landing.FlipMaxSeconds));
            float sideSpeed = Vector3.ProjectOnPlane(velocity - edge.Inward * inwardSpeed, Vector3.up).magnitude;
            float touchSpeed = 2f * way / arc.Seconds - inwardSpeed;
            return IsBesideEdge(edge, position) && sideSpeed <= MaxSideSpeed && touchSpeed <= MaxTouchSpeed
                   && IsOverEdge(edge, position, velocity, arc)
                   && IsFree(position, velocity, arc);
        }

        // Outside the edge and near it: under the platform there is no jump up.
        private bool IsBesideEdge(VaultEdge edge, Vector3 position) {
            float inside = Inside(edge, position);
            return inside <= 0f && inside >= -_configuration.VaultEdgeClearance - StartSlack;
        }

        private bool IsOverEdge(VaultEdge edge, Vector3 position, Vector3 velocity, FloorThrow arc) {
            float wanted = edge.FloorHeight + _landing.StandHeight + EdgeHeight;
            for (int i = 0; i <= Samples; i++) {
                Vector3 point = arc.PointAfter(position, velocity, arc.Seconds * i / Samples);
                float inside = Inside(edge, point);
                if (inside >= -EdgeOutside && inside <= EdgeInside && point.y < wanted)
                    return false;
            }

            return true;
        }

        // Nothing in the way, the edge's rocks and what stands on the platform alike.
        private bool IsFree(Vector3 position, Vector3 velocity, FloorThrow arc) {
            Vector3 from = position;
            for (int i = 1; i <= Samples; i++) {
                Vector3 to = arc.PointAfter(position, velocity, arc.Seconds * i / Samples);
                Vector3 piece = to - from;
                if (Physics.SphereCast(from, BodyRadius, piece.normalized, out _, piece.magnitude, _landing.FloorMask,
                        QueryTriggerInteraction.Ignore))
                    return false;

                from = to;
            }

            return true;
        }

        private static float Inside(VaultEdge edge, Vector3 point) =>
            Vector3.Dot(point - edge.Point, edge.Inward);
    }
}
