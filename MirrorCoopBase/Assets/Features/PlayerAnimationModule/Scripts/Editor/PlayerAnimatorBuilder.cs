using System.Collections.Generic;
using System.IO;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.EmoteModule.Data;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor {
    // Builds the player's animator controller from code, so it is never edited by hand. Its layers:
    // - Base Layer: Locomotion, a 2D blend by MoveX / MoveZ: idle in the middle, the eight walk directions around it
    //   (forward, back, left, right and the diagonals); its speed is MoveSpeed, so a sprint plays the walk faster;
    // - Fly (override): only Fall; PlayerAnimationDriver fades the layer's weight in while Fly is on, out when off;
    // - LongFly (override): a state per flight pose of the player animation configuration; LongFlightPose picks one and
    //   fades the layer in during a long flight;
    // - JumpStart (override): only the pack's jump start; PlayerAnimationDriver shows it when the rope carries the body
    //   off a floor;
    // - Landing (override): the pack's jump landing, the somersault's tuck (FlipClipDraft) and the configuration's somersaults
    //   (ClipPartBaker); LandingPose plays them when the
    //   body comes down on a floor after a flight;
    // - Emote (override, whole body, weight 1): Empty (an empty blend tree) and one state per emote of the emote
    //   catalog, entered from any state by the emote's trigger, back to Empty at its exit time or on EmoteStop;
    // - Slap (override, upper body mask, weight 1): Empty (an empty blend tree), the Slap trigger goes to Slap, Slap
    //   goes back to Empty;
    // - MeleeSwing (override, upper body mask, weight 1): Empty, and Swing (a 1D blend of the low, level and high blow
    //   clips by SwingAim) entered from any state by the MeleeSwing trigger, back to Empty at its end;
    // - RightFist (override, right fingers mask, weight 0): only the fist; RightFistLayer fades it in while a weapon is
    //   in the hand.
    // It also builds the upper body and right fingers masks and, the first time, the slap clip (SlapClipDraft) and the
    // fist clip (FistClipDraft, the clenched right hand of a pack jump).
    // Running it again rebuilds the controller in place (the asset keeps its GUID, so every reference keeps working) and
    // puts it on the humanoid in the player prefab.
    public static class PlayerAnimatorBuilder {
        public const string ControllerPath = ResourcesFolder + "/PlayerAnimator.controller";

        private const string ModuleFolder = "Assets/Features/PlayerAnimationModule";
        private const string ResourcesFolder = ModuleFolder + "/GameResources";
        private const string TemporaryPath = ResourcesFolder + "/PlayerAnimator.building.controller";
        private const string PlayerPrefabPath = "Assets/Features/PlayerModule/GameResources/Prefabs/DummyPlayer.prefab";
        private const string ClipsFolder = "Assets/Global/Packages/KevinIglesias/HumanAnimations/Animations/Male";
        private const string IdleClipPath = ClipsFolder + "/Idles/HumanM@Idle01.fbx";
        private const string WalkClipsPath = ClipsFolder + "/Movement/Walk/HumanM@Walk01_";
        private const string RunClipsPath = ClipsFolder + "/Movement/Run/HumanM@Run01_";
        private const string SprintClipsPath = ClipsFolder + "/Movement/Sprint/HumanM@Sprint01_";
        private const string FallClipPath = ClipsFolder + "/Movement/Jump/HumanM@Fall01.anim";
        private const string SlapClipPath = ResourcesFolder + "/Animations/PlayerSlap.anim";
        private const string UpperBodyMaskPath = ResourcesFolder + "/PlayerUpperBody.mask";
        private const string RightFingersMaskPath = ResourcesFolder + "/PlayerRightFingers.mask";
        private const string FistClipPath = ResourcesFolder + "/Animations/PlayerRightFist.anim";
        // A pack clip frame where the right hand is clenched hardest.
        private const string FistSourceClipPath = ClipsFolder + "/Movement/Jump/HumanM@Jump01 - Begin.fbx";
        private const float FistSourceSeconds = 0.2f;
        private const string FistState = "Fist";
        private const string SwingState = "Swing";
        private const string SwingLowClipPath = ResourcesFolder + "/Animations/PlayerHammerSwingLow.anim";
        private const string SwingLevelClipPath = ResourcesFolder + "/Animations/PlayerHammerSwingLevel.anim";
        private const string SwingHighClipPath = ResourcesFolder + "/Animations/PlayerHammerSwingHigh.anim";
        private const string LocomotionState = "Locomotion";
        private const string FallState = "Fall";
        private const string JumpStartClipPath = ClipsFolder + "/Movement/Jump/HumanM@Jump01 - Begin.fbx";
        private const string LandClipPath = ClipsFolder + "/Movement/Jump/HumanM@Jump01 - Land.fbx";
        private const string FlipClipPath = ResourcesFolder + "/Animations/PlayerLandingFlip.anim";
        // The other somersaults' clips, made by ClipPartBaker, one per state.
        private const string ClipFlipsPath = ResourcesFolder + "/Animations/Player";
        // The flight poses' clips, made by FlightClipBaker, one per state.
        private const string FlightClipsPath = ResourcesFolder + "/Animations/Player";
        private const string EmptyState = PlayerAnimatorParameters.EmptyStateName;
        private const string IntroSuffix = "Intro";

        [MenuItem("Tools/Animation/Build Player Animator")]
        public static void BuildAndAssign() {
            if (EditorApplication.isPlayingOrWillChangePlaymode) {
                Debug.LogError("Animation: leave Play mode before building the player animator.");
                return;
            }

            AnimatorController controller = Build();
            AssignToPlayer(controller);
            Debug.Log($"Animation: built {ControllerPath} and put it on the player prefab.");
        }

        // The controller as it is now, built first if it does not exist yet.
        public static AnimatorController LoadOrBuild() {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            return controller != null ? controller : Build();
        }

        public static AnimatorController Build() {
            EnsureResourcesFolder();
            AvatarMask upperBody = BuildMask(UpperBodyMaskPath, IsUpperBody);
            AvatarMask rightFingers = BuildMask(RightFingersMaskPath, part => part == AvatarMaskBodyPart.RightFingers);
            AssetDatabase.DeleteAsset(TemporaryPath);
            AnimatorController building = AnimatorController.CreateAnimatorControllerAtPath(TemporaryPath);
            Fill(building, upperBody, rightFingers);
            AssetDatabase.SaveAssets();
            ReplaceController();
            return AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        }

        private static void Fill(AnimatorController controller, AvatarMask upperBody, AvatarMask rightFingers) {
            controller.AddParameter(PlayerAnimatorParameters.MoveXName, AnimatorControllerParameterType.Float);
            controller.AddParameter(PlayerAnimatorParameters.MoveZName, AnimatorControllerParameterType.Float);
            controller.AddParameter(new AnimatorControllerParameter {
                name = PlayerAnimatorParameters.MoveSpeedName,
                type = AnimatorControllerParameterType.Float,
                defaultFloat = 1f
            });
            controller.AddParameter(PlayerAnimatorParameters.FlyName, AnimatorControllerParameterType.Bool);
            controller.AddParameter(PlayerAnimatorParameters.SlapName, AnimatorControllerParameterType.Trigger);
            controller.AddParameter(PlayerAnimatorParameters.EmoteStopName, AnimatorControllerParameterType.Trigger);
            controller.AddParameter(PlayerAnimatorParameters.MeleeSwingName, AnimatorControllerParameterType.Trigger);
            controller.AddParameter(PlayerAnimatorParameters.SwingAimName, AnimatorControllerParameterType.Float);

            AnimatorState locomotion = controller.CreateBlendTreeInController(LocomotionState, out BlendTree tree, 0);
            FillLocomotion(tree, LoadConfiguration().StrideSpeeds);
            locomotion.speedParameter = PlayerAnimatorParameters.MoveSpeedName;
            locomotion.speedParameterActive = true;
            controller.layers[0].stateMachine.defaultState = locomotion;

            AddWholeBodyPoseLayer(controller, PlayerAnimatorParameters.FlyLayerName, FallState, FallClipPath);
            AddFlightPosesLayer(controller, LoadFlightPoses());
            AddWholeBodyPoseLayer(controller, PlayerAnimatorParameters.JumpStartLayerName,
                PlayerAnimatorParameters.JumpStartStateName, JumpStartClipPath);
            AddDiveLayer(controller);
            AddLandingLayer(controller);
            AddEmoteLayer(controller, LoadEmotes());
            AddSlapLayer(controller, upperBody);
            AddMeleeSwingLayer(controller, upperBody);
            AddRightFistLayer(controller, rightFingers);
        }

        // Idle in the middle and the pack's walk, run and sprint clips around it, each where its feet go: its direction
        // (x right, z forward) times its speed in meters per second.
        private static void FillLocomotion(BlendTree tree, StrideSpeeds speeds) {
            tree.blendType = BlendTreeType.FreeformDirectional2D;
            tree.blendParameter = PlayerAnimatorParameters.MoveXName;
            tree.blendParameterY = PlayerAnimatorParameters.MoveZName;
            tree.AddChild(LoadClip(IdleClipPath), Vector2.zero);
            AddForwardClips(tree, WalkClipsPath, speeds.Walk);
            AddBackwardClips(tree, WalkClipsPath, speeds.Walk);
            AddForwardClips(tree, RunClipsPath, speeds.Run);
            AddBackwardClips(tree, RunClipsPath, speeds.RunBackward);
            AddForwardClips(tree, SprintClipsPath, speeds.Sprint);
        }

        // Forward and sideways.
        private static void AddForwardClips(BlendTree tree, string clipsPath, float speed) {
            AddMoveClip(tree, clipsPath + "Forward", new Vector2(0f, 1f), speed);
            AddMoveClip(tree, clipsPath + "Left", new Vector2(-1f, 0f), speed);
            AddMoveClip(tree, clipsPath + "Right", new Vector2(1f, 0f), speed);
            AddMoveClip(tree, clipsPath + "ForwardLeft", new Vector2(-1f, 1f), speed);
            AddMoveClip(tree, clipsPath + "ForwardRight", new Vector2(1f, 1f), speed);
        }

        private static void AddBackwardClips(BlendTree tree, string clipsPath, float speed) {
            AddMoveClip(tree, clipsPath + "Backward", new Vector2(0f, -1f), speed);
            AddMoveClip(tree, clipsPath + "BackwardLeft", new Vector2(-1f, -1f), speed);
            AddMoveClip(tree, clipsPath + "BackwardRight", new Vector2(1f, -1f), speed);
        }

        private static void AddMoveClip(BlendTree tree, string clipPath, Vector2 direction, float speed) =>
            tree.AddChild(LoadClip(clipPath + ".fbx"), direction.normalized * speed);

        // A layer over the locomotion with only one clip, over the whole body (the fall, the jump start). It starts at
        // weight 0 and PlayerAnimationDriver fades its weight in while it is needed and out after: an empty state in an
        // override layer would freeze the layer's last pose (or, writing defaults, pull the body to its rest pose).
        private static void AddWholeBodyPoseLayer(AnimatorController controller, string layerName, string stateName,
            string clipPath) {
            AnimatorStateMachine machine = AddHiddenWholeBodyLayer(controller, layerName);
            AnimatorState state = machine.AddState(stateName);
            state.motion = LoadClip(clipPath);
            machine.defaultState = state;
        }

        // The same kind of layer with the landing on the feet, our own somersault's tuck and the configuration's somersaults: LandingPose plays them.
        private static void AddSlideState(AnimatorStateMachine machine, string stateName, ClipPart part) {
            if (part.Clip == null) {
                Debug.LogError($"Animation: the landing's {stateName} has no clip.");
                return;
            }

            machine.AddState(stateName).motion = ClipPartBaker.Bake(part, $"{ClipFlipsPath}{stateName}.anim", true);
        }

        private static void AddLandingLayer(AnimatorController controller) {
            AnimatorStateMachine machine = AddHiddenWholeBodyLayer(controller, PlayerAnimatorParameters.LandingLayerName);
            AnimatorState land = machine.AddState(PlayerAnimatorParameters.LandStateName);
            land.motion = LoadClip(LandClipPath);
            machine.defaultState = land;
            machine.AddState(PlayerAnimatorParameters.FlipStateName).motion =
                FlipClipDraft.LoadOrCreate(FlipClipPath, LoadClip(IdleClipPath));

            SomersaultTurnsWriter.Write(LoadConfiguration());
            IReadOnlyList<ClipPart> flips = LoadConfiguration().LandingFlips;
            for (int i = 0; i < flips.Count; i++) {
                string stateName = PlayerAnimatorParameters.ClipFlipStateName(i);
                AnimatorState state = machine.AddState(stateName);
                if (flips[i].Clip == null)
                    Debug.LogError($"Animation: the landing somersault {i} has no clip.");
                else
                    state.motion = ClipPartBaker.Bake(flips[i], $"{ClipFlipsPath}{stateName}.anim", false);
            }

            AddRockHopStates(machine, LoadConfiguration().RockHopClips);
            AddSlideState(machine, PlayerAnimatorParameters.SlideStateName, LoadConfiguration().Slide);
            AddSlideState(machine, PlayerAnimatorParameters.SlideUpStateName, LoadConfiguration().SlideUp);
        }

        private static void AddRockHopStates(AnimatorStateMachine machine, IReadOnlyList<ClipPart> hops) {
            for (int i = 0; i < hops.Count; i++) {
                string stateName = PlayerAnimatorParameters.RockHopStateName(i);
                AnimatorState state = machine.AddState(stateName);
                if (hops[i].Clip == null)
                    Debug.LogError($"Animation: the jump to a near rock {i} has no clip.");
                else
                    state.motion = ClipPartBaker.Bake(hops[i], $"{ClipFlipsPath}{stateName}.anim", false);
            }
        }

        // The same kind of layer with a state per dive off a platform: DivePose plays the one it picks.
        private static void AddDiveLayer(AnimatorController controller) {
            AnimatorStateMachine machine = AddHiddenWholeBodyLayer(controller, PlayerAnimatorParameters.DiveLayerName);
            DiveSettings settings = LoadConfiguration().Dive;
            AddDiveStates(machine, settings.Clips, 0, true);
            // These come round onto the feet: there is no head to turn forward at their end.
            AddDiveStates(machine, settings.ThrowClips, settings.Clips.Length, false);
        }

        private static void AddDiveStates(AnimatorStateMachine machine, ClipPart[] dives, int firstIndex, bool endsHeadForward) {
            for (int i = 0; i < dives.Length; i++) {
                string stateName = PlayerAnimatorParameters.DiveStateName(firstIndex + i);
                AnimatorState state = machine.AddState(stateName);
                if (dives[i].Clip == null)
                    Debug.LogError($"Animation: the dive {firstIndex + i} has no clip.");
                else
                    state.motion = ClipPartBaker.Bake(dives[i], $"{ClipFlipsPath}{stateName}.anim", false, endsHeadForward);
            }
        }

        // The same kind of layer with a state per flight pose and no transitions: LongFlightPose plays the one it picks.
        private static void AddFlightPosesLayer(AnimatorController controller, IReadOnlyList<FlightPose> poses) {
            AnimatorStateMachine machine = AddHiddenWholeBodyLayer(controller, PlayerAnimatorParameters.LongFlyLayerName);
            for (int i = 0; i < poses.Count; i++) {
                string stateName = PlayerAnimatorParameters.FlightPoseStateName(i);
                AnimatorState state = machine.AddState(stateName);
                if (poses[i].Clip == null)
                    Debug.LogError($"Animation: the flight pose {i} has no clip.");
                else
                    state.motion = FlightClipBaker.Bake(poses[i], $"{FlightClipsPath}{stateName}.anim");
            }
        }

        private static IReadOnlyList<FlightPose> LoadFlightPoses() =>
            LoadConfiguration().FlightPoses;

        private static PlayerAnimationConfiguration LoadConfiguration() =>
            AddressableConfigurationLoader
                .Load<PlayerAnimationConfiguration>(Address.Configurations.PlayerAnimationConfiguration_Default);

        private static AnimatorStateMachine AddHiddenWholeBodyLayer(AnimatorController controller, string layerName) {
            controller.AddLayer(layerName);
            AnimatorControllerLayer[] layers = controller.layers;
            AnimatorControllerLayer layer = layers[layers.Length - 1];
            layer.defaultWeight = 0f;
            layer.blendingMode = AnimatorLayerBlendingMode.Override;
            controller.layers = layers;
            return layer.stateMachine;
        }

        // Over the flight layers and the whole body (no mask), at weight 1: an emote stops as soon as the player walks, jumps
        // or is in the air, so nothing else needs the legs while one plays, and a dance or a laugh moves the hips and
        // the legs too. The slap layer stays above it, so a slap during an emote still shows on the upper body.
        // Empty, a blend tree with no motions, by default (as in the slap layer); each emote's state plays the clip its
        // catalog entry names (the idle without one), entered from any state by its trigger (no exit time, so a new
        // emote replaces the one that plays, the same one starts again); a one-shot clip goes back to Empty at its exit
        // time, a looping one (a dance) plays on; both go back at once on EmoteStop. An emote with an intro clip enters an
        // intro state first, which plays once and goes on to the clip at its end with no blend (the clips are cut to join).
        // The other transitions keep the editor's default exit time and duration.
        private static void AddEmoteLayer(AnimatorController controller, IReadOnlyList<EmoteEntry> emotes) {
            controller.AddLayer(PlayerAnimatorParameters.EmoteLayerName);
            AnimatorControllerLayer[] layers = controller.layers;
            int layerIndex = layers.Length - 1;
            AnimatorControllerLayer emoteLayer = layers[layerIndex];
            emoteLayer.defaultWeight = 1f;
            emoteLayer.blendingMode = AnimatorLayerBlendingMode.Override;
            controller.layers = layers;

            AnimatorStateMachine machine = emoteLayer.stateMachine;
            AnimatorState empty = controller.CreateBlendTreeInController(EmptyState, out BlendTree _, layerIndex);
            machine.defaultState = empty;

            var names = new HashSet<string>();
            foreach (EmoteEntry emote in emotes) {
                string trigger = emote.TriggerName;
                if (string.IsNullOrEmpty(trigger) || IsTaken(controller, trigger) || names.Add(trigger) == false) {
                    Debug.LogError($"Animation: the emote {emote.DisplayName} needs a trigger name of its own (has '{trigger}').");
                    continue;
                }

                controller.AddParameter(trigger, AnimatorControllerParameterType.Trigger);
                AnimatorState state = machine.AddState(trigger);
                state.motion = emote.Clip != null ? emote.Clip : LoadClip(IdleClipPath);

                // With an intro clip the trigger enters the intro, which runs to its end and goes straight on to the
                // emote's clip; the intro stops on EmoteStop too.
                AnimatorState entry = state;
                if (emote.IntroClip != null) {
                    entry = machine.AddState(trigger + IntroSuffix);
                    entry.motion = emote.IntroClip;
                    AnimatorStateTransition next = entry.AddTransition(state);
                    next.hasExitTime = true;
                    next.exitTime = 1f;
                    next.hasFixedDuration = true;
                    next.duration = 0f;

                    AnimatorStateTransition stopIntro = entry.AddTransition(empty);
                    stopIntro.AddCondition(AnimatorConditionMode.If, 0f, PlayerAnimatorParameters.EmoteStopName);
                    stopIntro.hasExitTime = false;
                }

                AnimatorStateTransition start = machine.AddAnyStateTransition(entry);
                start.AddCondition(AnimatorConditionMode.If, 0f, trigger);
                start.hasExitTime = false;
                start.canTransitionToSelf = true;

                // A looping clip (a dance) plays until EmoteStop; a one-shot one goes back to Empty when it ends.
                if (state.motion is AnimationClip { isLooping: false })
                    state.AddTransition(empty, true);

                AnimatorStateTransition stop = state.AddTransition(empty);
                stop.AddCondition(AnimatorConditionMode.If, 0f, PlayerAnimatorParameters.EmoteStopName);
                stop.hasExitTime = false;
            }
        }

        // An emote's trigger must not clash with the controller's own parameters (Forward, Slap, ...).
        private static bool IsTaken(AnimatorController controller, string parameter) =>
            controller.parameters.Any(existing => existing.name == parameter);

        private static IReadOnlyList<EmoteEntry> LoadEmotes() =>
            AddressableConfigurationLoader.Load<EmoteCatalog>(Address.Configurations.EmoteCatalog_Default).Emotes;

        // Over the emotes, the upper body (the legs keep walking or falling), at weight 1: Empty, a blend tree with
        // no motions, by default; the Slap trigger goes from Empty to Slap, Slap goes back to Empty at its exit time.
        // Both transitions have the editor's default exit time and duration.
        private static void AddSlapLayer(AnimatorController controller, AvatarMask upperBody) {
            controller.AddLayer(PlayerAnimatorParameters.SlapLayerName);
            AnimatorControllerLayer[] layers = controller.layers;
            int layerIndex = layers.Length - 1;
            AnimatorControllerLayer slapLayer = layers[layerIndex];
            slapLayer.defaultWeight = 1f;
            slapLayer.blendingMode = AnimatorLayerBlendingMode.Override;
            slapLayer.avatarMask = upperBody;
            controller.layers = layers;

            AnimatorStateMachine machine = slapLayer.stateMachine;
            AnimatorState empty = controller.CreateBlendTreeInController(EmptyState, out BlendTree _, layerIndex);
            AnimatorState slap = machine.AddState(PlayerAnimatorParameters.SlapStateName);
            slap.motion = SlapClipDraft.LoadOrCreate(SlapClipPath, LoadClip(IdleClipPath));
            machine.defaultState = empty;

            AnimatorStateTransition start = empty.AddTransition(slap);
            start.AddCondition(AnimatorConditionMode.If, 0f, PlayerAnimatorParameters.SlapName);
            start.hasExitTime = false;

            slap.AddTransition(empty, true);
        }

        // Over the slap, the upper body (the legs keep walking), at weight 1: Empty by default; the MeleeSwing trigger
        // starts Swing from any state (again from its start during a blow), a 1D blend by SwingAim of the low (-70
        // degrees), level (0) and high (45) blows; Swing goes back to Empty at its end.
        private static void AddMeleeSwingLayer(AnimatorController controller, AvatarMask upperBody) {
            controller.AddLayer(PlayerAnimatorParameters.MeleeSwingLayerName);
            AnimatorControllerLayer[] layers = controller.layers;
            int layerIndex = layers.Length - 1;
            AnimatorControllerLayer layer = layers[layerIndex];
            layer.defaultWeight = 1f;
            layer.blendingMode = AnimatorLayerBlendingMode.Override;
            layer.avatarMask = upperBody;
            controller.layers = layers;

            AnimatorStateMachine machine = layer.stateMachine;
            AnimatorState empty = controller.CreateBlendTreeInController(EmptyState, out BlendTree _, layerIndex);
            AnimatorState swing = controller.CreateBlendTreeInController(SwingState, out BlendTree tree, layerIndex);
            AnimationClip idle = LoadClip(IdleClipPath);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = PlayerAnimatorParameters.SwingAimName;
            tree.useAutomaticThresholds = false;
            tree.AddChild(HammerSwingClipDraft.LoadOrCreate(SwingLowClipPath, HammerSwingClipDraft.Aim.Low, idle), -70f);
            tree.AddChild(HammerSwingClipDraft.LoadOrCreate(SwingLevelClipPath, HammerSwingClipDraft.Aim.Level, idle), 0f);
            tree.AddChild(HammerSwingClipDraft.LoadOrCreate(SwingHighClipPath, HammerSwingClipDraft.Aim.High, idle), 45f);
            machine.defaultState = empty;

            AnimatorStateTransition start = machine.AddAnyStateTransition(swing);
            start.AddCondition(AnimatorConditionMode.If, 0f, PlayerAnimatorParameters.MeleeSwingName);
            start.hasExitTime = false;
            start.duration = 0.03f;
            start.hasFixedDuration = true;
            start.canTransitionToSelf = true;

            AnimatorStateTransition end = swing.AddTransition(empty, true);
            end.exitTime = 0.9f;
            end.duration = 0.06f;
            end.hasFixedDuration = true;
        }

        // The last layer, over everything, masked to the right fingers, at weight 0 (RightFistLayer fades it): only the
        // fist, so the hand holds a weapon clenched whatever the arm does.
        private static void AddRightFistLayer(AnimatorController controller, AvatarMask rightFingers) {
            controller.AddLayer(PlayerAnimatorParameters.RightFistLayerName);
            AnimatorControllerLayer[] layers = controller.layers;
            AnimatorControllerLayer fistLayer = layers[layers.Length - 1];
            fistLayer.defaultWeight = 0f;
            fistLayer.blendingMode = AnimatorLayerBlendingMode.Override;
            fistLayer.avatarMask = rightFingers;
            controller.layers = layers;

            AnimatorState fist = fistLayer.stateMachine.AddState(FistState);
            fist.motion = FistClipDraft.LoadOrCreate(FistClipPath, LoadClip(FistSourceClipPath), FistSourceSeconds);
            fistLayer.stateMachine.defaultState = fist;
        }

        // A humanoid mask with the parts the rule takes. Created once, then changed in place (the asset keeps its GUID).
        private static AvatarMask BuildMask(string path, System.Func<AvatarMaskBodyPart, bool> isActive) {
            AvatarMask mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(path);
            if (mask == null) {
                mask = new AvatarMask();
                AssetDatabase.CreateAsset(mask, path);
            }

            for (AvatarMaskBodyPart part = 0; part < AvatarMaskBodyPart.LastBodyPart; part++)
                mask.SetHumanoidBodyPartActive(part, isActive(part));

            EditorUtility.SetDirty(mask);
            AssetDatabase.SaveAssets();
            return mask;
        }

        // The upper body of a humanoid: the trunk, the head, the arms and the fingers; not the root and the legs.
        private static bool IsUpperBody(AvatarMaskBodyPart part) =>
            part == AvatarMaskBodyPart.Body || part == AvatarMaskBodyPart.Head
            || part == AvatarMaskBodyPart.LeftArm || part == AvatarMaskBodyPart.RightArm
            || part == AvatarMaskBodyPart.LeftFingers || part == AvatarMaskBodyPart.RightFingers
            || part == AvatarMaskBodyPart.LeftHandIK || part == AvatarMaskBodyPart.RightHandIK;

        // The new controller's file takes the place of the old one's, whose meta (and GUID) stays; a controller is
        // always the file's main object, so references to it survive. The copied file still names its controller after
        // the temporary file, so the name is set to the file's again.
        private static void ReplaceController() {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) == null)
                AssetDatabase.MoveAsset(TemporaryPath, ControllerPath);
            else {
                File.Copy(FullPath(TemporaryPath), FullPath(ControllerPath), true);
                AssetDatabase.DeleteAsset(TemporaryPath);
                AssetDatabase.ImportAsset(ControllerPath, ImportAssetOptions.ForceUpdate);
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            string fileName = Path.GetFileNameWithoutExtension(ControllerPath);
            if (controller == null || controller.name == fileName)
                return;

            controller.name = fileName;
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        private static void AssignToPlayer(AnimatorController controller) {
            GameObject player = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try {
                Animator humanoid = player.GetComponentsInChildren<Animator>(true)
                    .FirstOrDefault(animator => animator.avatar != null && animator.avatar.isHuman);
                if (humanoid == null) {
                    Debug.LogError("Animation: the player prefab has no humanoid model.");
                    return;
                }

                humanoid.runtimeAnimatorController = controller;
                PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);
            } finally {
                PrefabUtility.UnloadPrefabContents(player);
            }
        }

        private static AnimationClip LoadClip(string path) {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(candidate => candidate.name.StartsWith("__preview__") == false);
            if (clip == null)
                Debug.LogError($"Animation: no animation clip in {path}.");
            return clip;
        }

        private static void EnsureResourcesFolder() {
            if (AssetDatabase.IsValidFolder(ResourcesFolder) == false)
                AssetDatabase.CreateFolder(ModuleFolder, "GameResources");
        }

        private static string FullPath(string assetPath) =>
            Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? string.Empty, assetPath);
    }
}
