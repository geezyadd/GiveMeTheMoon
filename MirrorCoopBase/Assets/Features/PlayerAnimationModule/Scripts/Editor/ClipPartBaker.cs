using UnityEditor;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Makes a landing's clip: the used part of the source humanoid clip with the body kept on one place (the game moves
    // it), its turn left in (a dive's is turned a little more on its way, so that its head ends up forward); its height over the floor stays only when asked (a slide lies low). The copy is made anew on every build in the same asset, so it keeps its GUID.
    public static class ClipPartBaker {
        private const float FrameRate = 60f;
        // Where the middle of a standing humanoid is, in the clip's units.
        private const float StandingHeight = 1f;
        private const string RootPlacePrefix = "RootT.";
        private const string RootHeightCurve = "RootT.y";
        private const string RootTurnPrefix = "RootQ.";
        private static readonly string[] RootTurnCurves = { "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };

        public static AnimationClip Bake(ClipPart part, string path, bool isHeightKept, bool endsHeadForward = false) {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null) {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }

            clip.ClearCurves();
            clip.frameRate = FrameRate;
            float end = Mathf.Min(part.EndSeconds, part.Clip.length);
            float seconds = Mathf.Max(end - part.StartSeconds, 1f / FrameRate);
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(part.Clip)) {
                string name = binding.propertyName;
                if (name.StartsWith(RootTurnPrefix))
                    continue;

                bool isPlaceHeld = name.StartsWith(RootPlacePrefix) && (isHeightKept == false || name != RootHeightCurve);
                AnimationUtility.SetEditorCurve(clip, binding, isPlaceHeld
                    ? AnimationCurve.Constant(0f, seconds, name == RootHeightCurve ? StandingHeight : 0f)
                    : Cut(AnimationUtility.GetEditorCurve(part.Clip, binding), part.StartSeconds, seconds));
            }

            CutTurn(clip, part, seconds, endsHeadForward);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(part.Clip);
            settings.loopTime = false;
            settings.startTime = 0f;
            settings.stopTime = seconds;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        // How the part turns the body, for joining it on its way.
        public static Quaternion[] Turns(ClipPart part) {
            var source = new AnimationCurve[RootTurnCurves.Length];
            for (int i = 0; i < source.Length; i++)
                source[i] = AnimationUtility.GetEditorCurve(part.Clip, RootTurnBinding(i));

            var turns = new Quaternion[Mathf.RoundToInt(part.Seconds / ClipPart.TurnStep) + 1];
            for (int i = 0; i < turns.Length; i++)
                turns[i] = Turn(source, part.StartSeconds + i * ClipPart.TurnStep);

            return turns;
        }

        private static AnimationCurve Cut(AnimationCurve source, float start, float seconds) {
            var cut = new AnimationCurve();
            int frames = FrameCount(seconds);
            for (int frame = 0; frame <= frames; frame++) {
                float time = seconds * frame / frames;
                cut.AddKey(time, source.Evaluate(start + time));
            }

            Smooth(cut);
            return cut;
        }

        private static void CutTurn(AnimationClip clip, ClipPart part, float seconds, bool endsHeadForward) {
            var source = new AnimationCurve[RootTurnCurves.Length];
            var cut = new AnimationCurve[RootTurnCurves.Length];
            for (int i = 0; i < RootTurnCurves.Length; i++) {
                source[i] = AnimationUtility.GetEditorCurve(part.Clip, RootTurnBinding(i));
                cut[i] = new AnimationCurve();
                if (source[i] == null) {
                    Debug.LogError($"Animation: the clip {part.Clip.name} has no humanoid root turn.");
                    return;
                }
            }

            float endYaw = endsHeadForward ? HeadYaw(Turn(source, part.StartSeconds + seconds)) : 0f;
            Quaternion last = Quaternion.identity;
            int frames = FrameCount(seconds);
            for (int frame = 0; frame <= frames; frame++) {
                float time = seconds * frame / frames;
                float at = part.StartSeconds + time;
                Quaternion turn = Quaternion.Euler(0f, -endYaw * frame / frames, 0f) * Turn(source, at);
                // The same turn has two signs: the curves must not jump between them.
                if (frame > 0 && Quaternion.Dot(last, turn) < 0f)
                    turn = new Quaternion(-turn.x, -turn.y, -turn.z, -turn.w);
                last = turn;
                for (int i = 0; i < cut.Length; i++)
                    cut[i].AddKey(time, turn[i]);
            }

            for (int i = 0; i < cut.Length; i++) {
                Smooth(cut[i]);
                AnimationUtility.SetEditorCurve(clip, RootTurnBinding(i), cut[i]);
            }
        }

        private static Quaternion Turn(AnimationCurve[] source, float time) =>
            new Quaternion(source[0].Evaluate(time), source[1].Evaluate(time), source[2].Evaluate(time),
                source[3].Evaluate(time)).normalized;

        // Where the head of a lying body points around the up axis, degrees from forward.
        private static float HeadYaw(Quaternion turn) {
            Vector3 head = turn * Vector3.up;
            return Mathf.Atan2(head.x, head.z) * Mathf.Rad2Deg;
        }

        private static int FrameCount(float seconds) =>
            Mathf.Max(Mathf.RoundToInt(seconds * FrameRate), 1);

        private static void Smooth(AnimationCurve curve) {
            for (int key = 0; key < curve.length; key++)
                curve.SmoothTangents(key, 0f);
        }

        private static EditorCurveBinding RootTurnBinding(int index) =>
            EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), RootTurnCurves[index]);
    }
}
