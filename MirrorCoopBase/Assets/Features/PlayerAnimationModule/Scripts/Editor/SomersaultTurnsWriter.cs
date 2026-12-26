using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Writes into the configuration how each landing somersault turns the body, for joining it on its way.
    public static class SomersaultTurnsWriter {
        public static void Write(PlayerAnimationConfiguration configuration) {
            var serialized = new SerializedObject(configuration);
            SerializedProperty flips = serialized.FindProperty("_landingFlips");
            for (int i = 0; i < flips.arraySize; i++) {
                if (configuration.LandingFlips[i].Clip == null)
                    continue;

                Quaternion[] turns = ClipPartBaker.Turns(configuration.LandingFlips[i]);
                SerializedProperty written = flips.GetArrayElementAtIndex(i).FindPropertyRelative(nameof(ClipPart.Turns));
                written.arraySize = turns.Length;
                for (int turn = 0; turn < turns.Length; turn++)
                    written.GetArrayElementAtIndex(turn).quaternionValue = turns[turn];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(configuration);
        }
    }
}
