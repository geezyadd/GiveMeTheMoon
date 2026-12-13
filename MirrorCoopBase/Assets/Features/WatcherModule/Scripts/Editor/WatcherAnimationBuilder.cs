using System;
using System.Collections.Generic;
using System.Linq;
using Features.WatcherModule.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Features.WatcherModule.Editor {
    // The watcher's own animator controller, from the pack's clips (the pack's files are not touched): one state per
    // WatcherClip named after it, no transitions (WatcherAnimator cross-fades in code). The pack's clips do not loop,
    // so the looping ones (idle, battle idle, walk, run, stunned) are looping copies in the module.
    internal static class WatcherAnimationBuilder {
        private const string PACK_ANIMATIONS = "Assets/Hatogame_new/Watcher/Animation/";
        private const string PACK_CLIP_FORMAT = PACK_ANIMATIONS + "Watcher@{0}.FBX";
        private const string ANIMATIONS = "Assets/Features/WatcherModule/GameResources/Animations/";
        private const string CONTROLLER_PATH = ANIMATIONS + "Watcher.controller";
        private const string LOOP_CLIP_FORMAT = ANIMATIONS + "Watcher_{0}.anim";
        private const string PREVIEW_PREFIX = "__preview__";

        // The pack's file name of each clip and whether it loops.
        private static readonly (WatcherClip clip, string packName, bool isLooping)[] _clips = {
            (WatcherClip.Idle, "idle", true),
            (WatcherClip.BattleIdle, "battleidle", true),
            (WatcherClip.Walk, "walk", true),
            (WatcherClip.Run, "run", true),
            (WatcherClip.Attack1, "attack1", false),
            (WatcherClip.Attack2, "attack2", false),
            (WatcherClip.Hit, "hit", false),
            (WatcherClip.Stun, "sturn", true),
            (WatcherClip.Die, "die", false)
        };

        public static AnimatorController Build(out IReadOnlyList<(WatcherClip clip, AnimationClip motion)> motions) {
            System.IO.Directory.CreateDirectory(ANIMATIONS);
            List<(WatcherClip, AnimationClip)> built = new();
            foreach ((WatcherClip clip, string packName, bool isLooping) in _clips) {
                AnimationClip source = LoadPackClip(packName);
                built.Add((clip, isLooping ? CreateLoopingCopy(source, packName) : source));
            }

            AnimatorController controller = LoadOrCreateController();
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState old in machine.states)
                machine.RemoveState(old.state);

            foreach ((WatcherClip clip, AnimationClip motion) in built) {
                AnimatorState state = machine.AddState(clip.ToString());
                state.motion = motion;
                if (clip == WatcherClip.Idle)
                    machine.defaultState = state;
            }

            EditorUtility.SetDirty(controller);
            motions = built;
            return controller;
        }

        // A rebuild keeps the asset (and its guid), only its states change.
        private static AnimatorController LoadOrCreateController() {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(CONTROLLER_PATH);
            return controller != null ? controller : AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_PATH);
        }

        private static AnimationClip LoadPackClip(string packName) {
            string path = string.Format(PACK_CLIP_FORMAT, packName);
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(candidate => candidate.name.StartsWith(PREVIEW_PREFIX, StringComparison.Ordinal) == false);
            if (clip == null)
                throw new InvalidOperationException($"[Watcher] No animation clip in {path}.");

            return clip;
        }

        private static AnimationClip CreateLoopingCopy(AnimationClip source, string packName) {
            string path = string.Format(LOOP_CLIP_FORMAT, packName);
            AnimationClip copy = UnityEngine.Object.Instantiate(source);
            copy.name = System.IO.Path.GetFileNameWithoutExtension(path);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(copy);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(copy, settings);
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing == null) {
                AssetDatabase.CreateAsset(copy, path);
                return copy;
            }

            EditorUtility.CopySerialized(copy, existing);
            existing.name = copy.name;
            UnityEngine.Object.DestroyImmediate(copy);
            EditorUtility.SetDirty(existing);
            return existing;
        }
    }
}
