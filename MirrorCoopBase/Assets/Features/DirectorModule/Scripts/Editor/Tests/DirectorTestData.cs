using System.Reflection;
using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    // Builds director data with the serialized fields set directly, as the inspector would.
    internal static class DirectorTestData {
        private const BindingFlags FIELD_FLAGS = BindingFlags.Instance | BindingFlags.NonPublic;

        public static DirectorConfiguration CreateConfiguration() =>
            ScriptableObject.CreateInstance<DirectorConfiguration>();

        public static void SetPhase(DirectorConfiguration configuration, string phaseField, float minSeconds, float maxSeconds,
                                    float maxCardTension = 0f) {
            DirectorPhaseSettings settings = new();
            Set(settings, "_minSeconds", minSeconds);
            Set(settings, "_maxSeconds", maxSeconds);
            Set(settings, "_maxCardTension", maxCardTension);
            Set(configuration, phaseField, settings);
        }

        public static ThreatDefinition CreateThreat(string id, float tension, float cooldownSeconds = 0f, int minLoop = 0, bool isPositive = false) {
            ThreatDefinition threat = new();
            Set(threat, "_id", id);
            Set(threat, "_tension", tension);
            Set(threat, "_cooldownSeconds", cooldownSeconds);
            Set(threat, "_minLoop", minLoop);
            Set(threat, "_isPositive", isPositive);
            return threat;
        }

        public static void Set(object target, string fieldName, object value) =>
            target.GetType().GetField(fieldName, FIELD_FLAGS).SetValue(target, value);
    }
}
