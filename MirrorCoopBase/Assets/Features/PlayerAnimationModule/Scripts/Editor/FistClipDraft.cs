using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Creates the player's right fist clip once, when it does not exist yet: the right hand's finger muscles of a pack
    // clip frame where the hand is clenched, held still and looping. Only those curves are written, so the clip moves
    // nothing else (its layer is masked to the right fingers too). After that the clip belongs to the Animation window:
    // an existing clip is never touched.
    public static class FistClipDraft {
        private const string RightFingerPrefix = "RightHand.";
        private const float Seconds = 1f;

        public static AnimationClip LoadOrCreate(string path, AnimationClip source, float sourceSeconds) {
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null || source == null)
                return existing;

            AnimationClip clip = new();
            EditorCurveBinding[] fingers = AnimationUtility.GetCurveBindings(source)
                .Where(binding => binding.propertyName.StartsWith(RightFingerPrefix))
                .ToArray();
            if (fingers.Length == 0)
                Debug.LogError($"Animation: {source.name} has no right finger muscles; the fist clip stays empty.");

            foreach (EditorCurveBinding binding in fingers) {
                float value = AnimationUtility.GetEditorCurve(source, binding).Evaluate(sourceSeconds);
                AnimationUtility.SetEditorCurve(clip, binding, AnimationCurve.Constant(0f, Seconds, value));
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            AssetDatabase.SaveAssets();
            return clip;
        }
    }
}
