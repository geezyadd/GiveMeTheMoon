using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Creates the player's melee blow clips once, when they do not exist yet: an overhead blow of the right arm aimed
    // low (looking down), level and high. Each starts and ends where the hand holds a melee weapon at rest, lifts it over
    // the head, brings it down to the aim and holds there a moment. The arm's keys are humanoid muscles fitted so the
    // hand lands where the weapon grip wants it (rest, the aim); the trunk leans back on the wind-up and into the blow.
    // The rest of the body keeps the idle. After that the clips belong to the Animation window: an existing clip is
    // never touched.
    public static class HammerSwingClipDraft {
        public const float Seconds = 0.62f;
        private const float SampleRate = 30f;

        // Rest, the wind-up, the strike, the strike held, back at rest. The strike comes well before the blow lands
        // (MeleeSwing: 0.36 s), as the physical arm follows the pose about 0.1-0.15 s late; it is held until then, so the
        // hit stop freezes the strike pose.
        private static readonly float[] KeyTimes = { 0f, 0.09f, 0.17f, 0.36f, Seconds };

        private static readonly string[] ArmMuscles = {
            "Right Shoulder Down-Up", "Right Shoulder Front-Back", "Right Arm Down-Up", "Right Arm Front-Back",
            "Right Arm Twist In-Out", "Right Forearm Stretch", "Right Forearm Twist In-Out", "Right Hand Down-Up",
            "Right Hand In-Out"
        };

        // Positive leans back, negative into the blow.
        private static readonly Dictionary<string, float[]> TrunkKeys = new() {
            ["Spine Front-Back"] = new[] { 0f, 0.3f, -0.4f, -0.4f, 0f },
            ["Chest Front-Back"] = new[] { 0f, 0.3f, -0.4f, -0.4f, 0f },
        };

        public enum Aim { Low, Level, High }

        // Rest, wind-up and strike, the arm muscles in ArmMuscles' order.
        private static float[][] ArmKeys(Aim aim) => aim switch {
            Aim.Low => new[] {
                new[] { -0.23f, -0.49f, -0.43f, 0.42f, -0.26f, 0.14f, 0.34f, 0.32f, -0.34f },
                new[] { 0.60f, 0.00f, 0.50f, -0.02f, 1.00f, -0.40f, 0.60f, 0.85f, -1.00f },
                new[] { 0.06f, -0.35f, -0.27f, 0.07f, -0.54f, 0.30f, 0.98f, 0.60f, 0.78f },
            },
            Aim.High => new[] {
                new[] { -0.32f, -0.41f, -0.31f, -0.43f, 0.37f, 0.15f, 0.14f, 0.06f, -0.21f },
                new[] { 0.60f, 0.00f, 0.80f, 0.70f, 1.00f, -0.22f, 0.00f, -0.42f, 0.02f },
                new[] { 0.60f, -0.48f, 0.51f, -0.48f, 0.54f, 0.29f, 0.88f, 0.58f, 0.93f },
            },
            _ => new[] {
                new[] { -0.26f, -0.48f, -0.59f, 0.02f, 0.17f, 0.15f, 0.17f, 0.10f, -0.22f },
                new[] { 0.60f, 0.00f, 0.80f, 0.70f, 0.98f, -0.20f, 0.00f, -0.40f, -0.13f },
                new[] { 0.48f, -0.49f, 0.11f, -0.42f, 0.05f, 0.30f, 0.95f, 0.59f, 0.82f },
            },
        };

        public static AnimationClip LoadOrCreate(string path, Aim aim, AnimationClip idle) {
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null || idle == null)
                return existing;

            float[][] arm = ArmKeys(aim);
            AnimationClip clip = new() { frameRate = SampleRate };
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(idle)) {
                AnimationCurve source = AnimationUtility.GetEditorCurve(idle, binding);
                int armIndex = System.Array.IndexOf(ArmMuscles, binding.propertyName);
                AnimationCurve curve = armIndex >= 0
                    ? Keyed(new[] { arm[0][armIndex], arm[1][armIndex], arm[2][armIndex], arm[2][armIndex], arm[0][armIndex] })
                    : TrunkKeys.TryGetValue(binding.propertyName, out float[] lean)
                        ? Leaned(source, lean)
                        : Held(source);
                AnimationUtility.SetEditorCurve(clip, binding, curve);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = false;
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

        // The idle's first value with a lean added at each key.
        private static AnimationCurve Leaned(AnimationCurve source, float[] lean) {
            float start = source.Evaluate(0f);
            float[] values = new float[lean.Length];
            for (int i = 0; i < lean.Length; i++)
                values[i] = start + lean[i];
            return Keyed(values);
        }

        // The idle's first frame held still: the blow's body does not breathe.
        private static AnimationCurve Held(AnimationCurve source) =>
            new(new Keyframe(0f, source.Evaluate(0f)), new Keyframe(Seconds, source.Evaluate(0f)));
    }
}
