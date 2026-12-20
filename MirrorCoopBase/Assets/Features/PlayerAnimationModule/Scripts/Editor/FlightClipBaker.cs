using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Makes a flight pose's clip: a copy of the source humanoid clip with the whole body turned around its centre. The
    // copy is made anew on every build in the same asset, so it keeps its GUID.
    public static class FlightClipBaker {
        private const float FallbackFrameRate = 30f;
        private static readonly string[] RootTurnCurves = { "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };

        public static AnimationClip Bake(FlightPose pose, string path) {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null) {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }

            clip.ClearCurves();
            clip.frameRate = pose.Clip.frameRate > 0f ? pose.Clip.frameRate : FallbackFrameRate;
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(pose.Clip))
                AnimationUtility.SetEditorCurve(clip, binding, AnimationUtility.GetEditorCurve(pose.Clip, binding));
            TurnRoot(clip, pose);
            AnimationUtility.SetAnimationClipSettings(clip, AnimationUtility.GetAnimationClipSettings(pose.Clip));
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void TurnRoot(AnimationClip clip, FlightPose pose) {
            var source = new AnimationCurve[RootTurnCurves.Length];
            var turned = new AnimationCurve[RootTurnCurves.Length];
            for (int i = 0; i < RootTurnCurves.Length; i++) {
                source[i] = AnimationUtility.GetEditorCurve(pose.Clip, RootTurnBinding(i));
                turned[i] = new AnimationCurve();
                if (source[i] == null) {
                    Debug.LogError($"Animation: the flight clip {pose.Clip.name} has no humanoid root turn.");
                    return;
                }
            }

            Quaternion turn = Quaternion.Euler(pose.Turn);
            Quaternion last = Quaternion.identity;
            int frames = Mathf.Max(Mathf.RoundToInt(pose.Clip.length * clip.frameRate), 1);
            for (int frame = 0; frame <= frames; frame++) {
                float time = pose.Clip.length * frame / frames;
                Quaternion root = turn * new Quaternion(source[0].Evaluate(time), source[1].Evaluate(time),
                    source[2].Evaluate(time), source[3].Evaluate(time)).normalized;
                // The same turn has two signs: the curves must not jump between them.
                if (frame > 0 && Quaternion.Dot(last, root) < 0f)
                    root = new Quaternion(-root.x, -root.y, -root.z, -root.w);
                last = root;
                for (int i = 0; i < turned.Length; i++)
                    turned[i].AddKey(time, root[i]);
            }

            for (int i = 0; i < turned.Length; i++) {
                for (int key = 0; key < turned[i].length; key++)
                    turned[i].SmoothTangents(key, 0f);
                AnimationUtility.SetEditorCurve(clip, RootTurnBinding(i), turned[i]);
            }
        }

        private static EditorCurveBinding RootTurnBinding(int index) =>
            EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), RootTurnCurves[index]);
    }
}
