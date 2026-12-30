using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Creates the clip of the player's landing somersault once, when it does not exist yet: the idle's first frame tucked
    // up and opened again (the key values are humanoid muscles). It holds no turn: the body is turned by the game
    // (FloorFlipTurn). After that the clip belongs to the Animation window: an existing clip is never touched.
    public static class FlipClipDraft {
        private const float Seconds = 1f;

        // Flying in stretched, the tuck, the tuck's end, the legs out for the floor.
        private static readonly float[] KeyTimes = { 0f, 0.22f, 0.62f, 0.88f };

        private static readonly Dictionary<string, float[]> KeyValues = new() {
            ["Spine Front-Back"] = new[] { 0.1f, -0.8f, -0.8f, -0.1f },
            ["Chest Front-Back"] = new[] { 0.1f, -0.8f, -0.8f, -0.1f },
            ["UpperChest Front-Back"] = new[] { 0.1f, -0.8f, -0.8f, -0.1f },
            ["Neck Nod Down-Up"] = new[] { 0f, -0.7f, -0.6f, -0.2f },
            ["Head Nod Down-Up"] = new[] { 0f, -0.7f, -0.6f, -0.2f },
            ["Left Upper Leg Front-Back"] = new[] { 0.5f, -0.9f, -0.95f, 0.1f },
            ["Right Upper Leg Front-Back"] = new[] { 0.4f, -0.85f, -0.95f, 0.25f },
            ["Left Lower Leg Stretch"] = new[] { 0.7f, -0.9f, -0.9f, 0.6f },
            ["Right Lower Leg Stretch"] = new[] { 0.6f, -0.85f, -0.9f, 0.6f },
            ["Left Arm Down-Up"] = new[] { 0.2f, -0.35f, -0.35f, 0.3f },
            ["Right Arm Down-Up"] = new[] { 0.2f, -0.35f, -0.35f, 0.3f },
            ["Left Arm Front-Back"] = new[] { 0.4f, 0.8f, 0.8f, 0.2f },
            ["Right Arm Front-Back"] = new[] { 0.4f, 0.8f, 0.8f, 0.2f },
            ["Left Forearm Stretch"] = new[] { 0.7f, -0.2f, -0.2f, 0.7f },
            ["Right Forearm Stretch"] = new[] { 0.7f, -0.2f, -0.2f, 0.7f },
        };

        public static AnimationClip LoadOrCreate(string path, AnimationClip idle) {
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null || idle == null)
                return existing;

            AnimationClip clip = new() { frameRate = 60f };
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(idle)) {
                AnimationCurve curve = KeyValues.TryGetValue(binding.propertyName, out float[] values)
                    ? Keyed(values)
                    : AnimationCurve.Constant(0f, Seconds, AnimationUtility.GetEditorCurve(idle, binding).Evaluate(0f));
                AnimationUtility.SetEditorCurve(clip, binding, curve);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(idle);
            settings.loopTime = false;
            settings.startTime = 0f;
            settings.stopTime = Seconds;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            AssetDatabase.SaveAssets();
            return clip;
        }

        private static AnimationCurve Keyed(float[] values) {
            AnimationCurve curve = new();
            for (int i = 0; i < KeyTimes.Length; i++)
                curve.AddKey(KeyTimes[i], values[i]);
            for (int i = 0; i < curve.length; i++) {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            }

            return curve;
        }
    }
}
