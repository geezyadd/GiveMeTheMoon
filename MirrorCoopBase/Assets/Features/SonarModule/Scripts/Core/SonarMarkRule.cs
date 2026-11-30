using Features.SonarModule.Contracts;
using Features.SonarModule.Data;
using Features.SonarModule.Scripts.Configurations;
using UnityEngine;

namespace Features.SonarModule.Scripts.Core {
    // The server's check of a mark: only the navigator at the console marks, only a contact the sonar really has and
    // whose kind may be marked; at the limit a new mark takes the oldest one's place. Marking a marked contact again
    // renews it. A mark stays until someone reaches its object, or for its kind's time if it has one.
    public sealed class SonarMarkRule : ISonarMarkRule {
        private const double NEVER = 0.0;

        private readonly SonarConfiguration _sonarConfiguration;

        public SonarMarkRule(SonarConfiguration sonarConfiguration) =>
            _sonarConfiguration = sonarConfiguration;

        public SonarMarkResult Evaluate(SonarMarkRequest request) {
            if (request.IsNavigator == false)
                return SonarMarkResult.NotNavigator;

            if (request.IsContactFound == false)
                return SonarMarkResult.UnknownContact;

            if (request.IsMarkable == false)
                return SonarMarkResult.NotMarkable;

            if (request.IsAlreadyMarked)
                return SonarMarkResult.Refreshed;

            return request.ActiveMarkCount >= _sonarConfiguration.MarkLimit ? SonarMarkResult.ReplacesOldest : SonarMarkResult.Marked;
        }

        // The marker floats over the top of its object.
        public SonarMark CreateMark(SonarContact contact, double now) =>
            new(contact.Id, contact.Kind.Id, contact.Position + Vector3.up * contact.Radius, contact.Kind.MarkSeconds > 0f ? now + contact.Kind.MarkSeconds : NEVER);

        public bool IsExpired(double expiresAt, double now) =>
            expiresAt != NEVER && now >= expiresAt;

        // On the ground plane: a point's platform lies below the ship.
        public bool IsReached(SonarContact contact, Vector3 position) {
            float reach = contact.Kind.MarkReachMeters > 0f ? contact.Kind.MarkReachMeters : contact.Radius + _sonarConfiguration.MarkEdgeReachMeters;
            Vector2 offset = new(position.x - contact.Position.x, position.z - contact.Position.z);
            return offset.sqrMagnitude <= reach * reach;
        }
    }
}
