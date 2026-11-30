using Features.SonarModule.Contracts;
using Features.SonarModule.Data;
using UnityEngine;

namespace Features.SonarModule.Scripts.Core {
    public interface ISonarMarkRule {
        public SonarMarkResult Evaluate(SonarMarkRequest request);
        public SonarMark CreateMark(SonarContact contact, double now);
        public bool IsExpired(double expiresAt, double now);
        // Someone at this position has reached the marked contact.
        public bool IsReached(SonarContact contact, Vector3 position);
    }
}
