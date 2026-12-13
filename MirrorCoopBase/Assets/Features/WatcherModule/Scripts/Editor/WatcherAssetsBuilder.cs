using System;
using System.Collections.Generic;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.Editor;
using Features.CodeGeneratorModule.CustomCodeGeneratorModule.Scripts.Editor.EditorWindow;
using Features.TargetModule;
using Features.WatcherModule.Body;
using Features.WatcherModule.Brain;
using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Mirror;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.WatcherModule.Editor {
    // Builds the watcher's assets from the pack's model and clips (the pack's files are not touched): the animator
    // controller (WatcherAnimationBuilder), the networked prefab and the configuration (Addressables Configurations,
    // Address_g.cs regenerated) that points at it. The prefab: the root (layer FieldRock) with the network identity and transform (ship space),
    // the kinematic body and trigger sphere the weapons and the slap strike, the slap Target, the brain and the body's
    // components; under it the pack's model scaled to the body size, with its animator, WatcherAnimator and the tail's
    // Animation Rigging (a ChainIK on the three tail bones toward a target on a ship-space spring, WatcherTailLag). Run again after the pack or the numbers change.
    public static class WatcherAssetsBuilder {
        private const string ROOT = "Assets/Features/WatcherModule/GameResources/";
        private const string PREFAB_PATH = ROOT + "Prefabs/Watcher.prefab";
        private const string CONFIGURATION_PATH = ROOT + "Configurations/WatcherConfiguration_Default.asset";
        private const string CONFIGURATION_GROUP = "Configurations";
        private const string MODEL_PATH = "Assets/Hatogame_new/Watcher/Mesh/Watcher_skin.FBX";
        private const string PACK_MATERIAL_PATH = "Assets/Hatogame_new/Watcher/Material/WatcherA_Mat.mat";
        private const string MATERIAL_PATH = ROOT + "Materials/Watcher.mat";
        private const string LIT_SHADER = "Universal Render Pipeline/Lit";
        private const string NORMAL_MAP_KEYWORD = "_NORMALMAP";
        private const string METALLIC_MAP_KEYWORD = "_METALLICSPECGLOSSMAP";
        private const string PACK_ALBEDO = "_MainTex";
        private const string PACK_SMOOTHNESS = "_Glossiness";
        private const string LIT_ALBEDO = "_BaseMap";
        private const string LIT_SMOOTHNESS = "_Smoothness";
        private const string NORMAL_MAP = "_BumpMap";
        private const string METALLIC_MAP = "_MetallicGlossMap";
        private const string HIT_LAYER = "FieldRock";
        private const string MODEL_NAME = "Model";
        private const string AIM_POINT_NAME = "AimPoint";
        private const string CARRY_POINT_NAME = "CarryPoint";
        private const string TAIL_RIG_NAME = "TailRig";
        // The longest side of the body, meters (the pack's model is scaled to it).
        private const float BODY_SIZE = 1.6f;
        // The hit sphere's radius, as a share of the body size.
        private const float HITBOX_SHARE = 0.45f;
        // The slap's aim point sits this far above the body's middle, as a share of the body size (toward a player on the
        // deck above it).
        private const float AIM_ABOVE_SHARE = 0.4f;
        // The carried parcel hangs this far below the body's middle, as a share of the body size.
        private const float CARRY_BELOW_SHARE = 0.55f;
        private const string TAIL_REST_NAME = "TailRest";
        private const string TAIL_TARGET_NAME = "TailTarget";
        private const string TAIL_IK_NAME = "TailIK";
        private const int TAIL_IK_ITERATIONS = 10;
        private const float TAIL_IK_TOLERANCE = 0.001f;

        private static readonly string[] _tailBones = { "BN_Tail_01", "BN_Tail_02", "BN_Tail_03" };

        [MenuItem("Tools/Watcher/Build Watcher Assets")]
        public static void Build() {
            AnimatorController controller = WatcherAnimationBuilder.Build(out IReadOnlyList<(WatcherClip clip, AnimationClip motion)> motions);
            GameObject prefab = BuildPrefab(controller, motions, BuildMaterial());
            BuildConfiguration(prefab.GetComponent<NetworkIdentity>());
            AssetDatabase.SaveAssets();
            Debug.Log($"[Watcher] Built {PREFAB_PATH} and {CONFIGURATION_PATH}.");
        }

        // The pack's material is the built-in Standard shader (magenta under URP): a URP Lit copy with its textures.
        private static Material BuildMaterial() {
            Material source = AssetDatabase.LoadAssetAtPath<Material>(PACK_MATERIAL_PATH);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MATERIAL_PATH);
            if (material == null) {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(MATERIAL_PATH));
                material = new Material(Shader.Find(LIT_SHADER));
                AssetDatabase.CreateAsset(material, MATERIAL_PATH);
            }

            material.shader = Shader.Find(LIT_SHADER);
            material.SetTexture(LIT_ALBEDO, source.GetTexture(PACK_ALBEDO));
            material.SetTexture(NORMAL_MAP, source.GetTexture(NORMAL_MAP));
            material.SetTexture(METALLIC_MAP, source.GetTexture(METALLIC_MAP));
            material.SetFloat(LIT_SMOOTHNESS, source.GetFloat(PACK_SMOOTHNESS));
            material.EnableKeyword(NORMAL_MAP_KEYWORD);
            material.EnableKeyword(METALLIC_MAP_KEYWORD);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject BuildPrefab(AnimatorController controller, IReadOnlyList<(WatcherClip clip, AnimationClip motion)> motions,
                                              Material material) {
            GameObject root = new("Watcher") { layer = LayerMask.NameToLayer(HIT_LAYER) };
            try {
                AnimationClip idle = motions.First(motion => motion.clip == WatcherClip.Idle).motion;
                Transform model = AddModel(root.transform, material, idle);
                Transform aimPoint = AddPoint(root.transform, AIM_POINT_NAME, Vector3.up * BODY_SIZE * AIM_ABOVE_SHARE);
                Transform carryPoint = AddPoint(root.transform, CARRY_POINT_NAME, Vector3.down * BODY_SIZE * CARRY_BELOW_SHARE);
                AddRootComponents(root, aimPoint, carryPoint);
                AddAnimation(root, model, controller, motions);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PREFAB_PATH));
                return PrefabUtility.SaveAsPrefabAsset(root, PREFAB_PATH);
            } finally {
                Object.DestroyImmediate(root);
            }
        }

        // The pack's model with our material, scaled to the body size with its middle on the root, both measured in the
        // idle pose (the clips lift the skeleton well above the bind pose, so the bind pose's bounds would be wrong).
        private static Transform AddModel(Transform root, Material material, AnimationClip idle) {
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(MODEL_PATH);
            Transform model = ((GameObject)PrefabUtility.InstantiatePrefab(source)).transform;
            model.name = MODEL_NAME;
            model.SetParent(root, false);
            SkinnedMeshRenderer[] renderers = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer renderer in renderers)
                renderer.sharedMaterial = material;

            idle.SampleAnimation(model.gameObject, 0f);
            Bounds bounds = MeasurePose(renderers);
            float longest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            model.localScale = Vector3.one * (BODY_SIZE / longest);
            idle.SampleAnimation(model.gameObject, 0f);
            model.localPosition = -MeasurePose(renderers).center;
            Debug.Log($"[Watcher] The model measured {bounds.size} m in its idle pose, scaled by {BODY_SIZE / longest:0.###}.");
            return model;
        }

        // The skinned meshes as posed now (baked), in world space.
        private static Bounds MeasurePose(SkinnedMeshRenderer[] renderers) {
            Mesh baked = new();
            bool hasPoint = false;
            Bounds bounds = default;
            try {
                foreach (SkinnedMeshRenderer renderer in renderers) {
                    renderer.BakeMesh(baked, true);
                    Matrix4x4 toWorld = Matrix4x4.TRS(renderer.transform.position, renderer.transform.rotation, Vector3.one);
                    foreach (Vector3 vertex in baked.vertices) {
                        Vector3 point = toWorld.MultiplyPoint3x4(vertex);
                        if (hasPoint)
                            bounds.Encapsulate(point);
                        else
                            bounds = new Bounds(point, Vector3.zero);

                        hasPoint = true;
                    }
                }
            } finally {
                Object.DestroyImmediate(baked);
            }

            return bounds;
        }

        private static Transform AddPoint(Transform root, string name, Vector3 localPosition) {
            Transform point = new GameObject(name).transform;
            point.SetParent(root, false);
            point.localPosition = localPosition;
            return point;
        }

        private static void AddRootComponents(GameObject root, Transform aimPoint, Transform carryPoint) {
            root.AddComponent<NetworkIdentity>();
            Rigidbody body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            SphereCollider hitSphere = root.AddComponent<SphereCollider>();
            hitSphere.isTrigger = true;
            hitSphere.radius = BODY_SIZE * HITBOX_SHARE;
            root.AddComponent<ZenAutoInjecter>();
            root.AddComponent<WatcherShipMount>();
            WatcherMotor motor = root.AddComponent<WatcherMotor>();
            WatcherHealth health = root.AddComponent<WatcherHealth>();
            WatcherStateSync stateSync = root.AddComponent<WatcherStateSync>();
            WatcherParcelCarrier carrier = root.AddComponent<WatcherParcelCarrier>();
            Target target = root.AddComponent<Target>();
            WatcherSlapReaction slapReaction = root.AddComponent<WatcherSlapReaction>();
            WatcherTreeRunner runner = root.AddComponent<WatcherTreeRunner>();
            WatcherHitbox hitbox = root.AddComponent<WatcherHitbox>();
            NetworkTransformUnreliable networkTransform = root.AddComponent<NetworkTransformUnreliable>();
            networkTransform.target = root.transform;
            networkTransform.coordinateSpace = CoordinateSpace.Local;
            networkTransform.syncScale = false;

            Set(hitbox, "_health", health);
            Set(carrier, "_carryPoint", carryPoint);
            SetTarget(target, aimPoint, body);
            Set(slapReaction, ("_target", target), ("_health", health), ("_motor", motor), ("_parcelCarrier", carrier));
            Set(runner, ("_motor", motor), ("_health", health), ("_slapReaction", slapReaction), ("_parcelCarrier", carrier), ("_stateSync", stateSync));
        }

        private static void SetTarget(Target target, Transform aimPoint, Rigidbody body) {
            SerializedObject serialized = new(target);
            serialized.FindProperty("_kinds").intValue = (int)TargetKind.Hittable;
            serialized.FindProperty("_aimPoint").objectReferenceValue = aimPoint;
            SerializedProperty parts = serialized.FindProperty("_parts");
            parts.arraySize = 1;
            parts.GetArrayElementAtIndex(0).objectReferenceValue = body;
            serialized.FindProperty("_onlyWhileSimulated").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddAnimation(GameObject root, Transform model, AnimatorController controller,
                                         IReadOnlyList<(WatcherClip clip, AnimationClip motion)> motions) {
            Animator animator = model.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            AddTailRig(root.transform, model);
            WatcherAnimator watcherAnimator = model.gameObject.AddComponent<WatcherAnimator>();
            Set(watcherAnimator, ("_animator", animator), ("_body", root.transform), ("_stateSync", root.GetComponent<WatcherStateSync>()),
                ("_health", root.GetComponent<WatcherHealth>()));
            SerializedObject serialized = new(watcherAnimator);
            SerializedProperty clips = serialized.FindProperty("_clips");
            clips.arraySize = motions.Count;
            for (int i = 0; i < motions.Count; i++) {
                SerializedProperty binding = clips.GetArrayElementAtIndex(i);
                binding.FindPropertyRelative("_clip").intValue = (int)motions[i].clip;
                binding.FindPropertyRelative("_motion").objectReferenceValue = motions[i].motion;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // The tail: a ChainIK constraint from its first to its last bone reaching for TailTarget, which WatcherTailLag moves
        // on a spring in ship space toward TailRest (the tip's place in the idle pose, on the pelvis). The IK only turns
        // the bones, so the tail bends and swings but never stretches.
        private static void AddTailRig(Transform root, Transform model) {
            Transform first = FindChild(model, _tailBones[0]);
            Transform tip = FindChild(model, _tailBones[_tailBones.Length - 1]);
            Transform rest = new GameObject(TAIL_REST_NAME).transform;
            rest.SetParent(first.parent, false);
            rest.position = tip.position;
            Transform target = AddPoint(root, TAIL_TARGET_NAME, root.InverseTransformPoint(tip.position));

            Transform rigObject = new GameObject(TAIL_RIG_NAME).transform;
            rigObject.SetParent(model, false);
            Rig rig = rigObject.gameObject.AddComponent<Rig>();
            ChainIKConstraint chain = new GameObject(TAIL_IK_NAME).AddComponent<ChainIKConstraint>();
            chain.transform.SetParent(rigObject, false);
            ChainIKConstraintData data = chain.data;
            data.root = first;
            data.tip = tip;
            data.target = target;
            data.chainRotationWeight = 1f;
            data.tipRotationWeight = 0f;
            data.maxIterations = TAIL_IK_ITERATIONS;
            data.tolerance = TAIL_IK_TOLERANCE;
            data.maintainTargetPositionOffset = false;
            data.maintainTargetRotationOffset = false;
            chain.data = data;

            RigBuilder rigBuilder = model.gameObject.AddComponent<RigBuilder>();
            rigBuilder.layers.Add(new RigLayer(rig, true));
            WatcherTailLag lag = model.gameObject.AddComponent<WatcherTailLag>();
            Set(lag, ("_rest", rest), ("_target", target), ("_body", root));
        }

        private static void BuildConfiguration(NetworkIdentity prefab) {
            WatcherConfiguration configuration = AssetDatabase.LoadAssetAtPath<WatcherConfiguration>(CONFIGURATION_PATH);
            if (configuration == null) {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CONFIGURATION_PATH));
                configuration = ScriptableObject.CreateInstance<WatcherConfiguration>();
                AssetDatabase.CreateAsset(configuration, CONFIGURATION_PATH);
            }

            Set(configuration, "_prefab", prefab);
            EditorUtility.SetDirty(configuration);
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            AddressableAssetGroup group = settings != null ? settings.FindGroup(CONFIGURATION_GROUP) : null;
            if (group == null)
                throw new InvalidOperationException($"[Watcher] No Addressables group {CONFIGURATION_GROUP}.");

            AddressableAssetEntry entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(CONFIGURATION_PATH), group);
            entry.address = System.IO.Path.GetFileNameWithoutExtension(CONFIGURATION_PATH);
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
            AssetDatabase.SaveAssets();
            CodeGeneration.GenerateByGenerator(typeof(AddressablesConstantGenerator));
        }

        private static void Set(Object owner, string field, Object value) =>
            Set(owner, (field, value));

        private static void Set(Object owner, params (string field, Object value)[] fields) {
            SerializedObject serialized = new(owner);
            foreach ((string field, Object value) in fields)
                serialized.FindProperty(field).objectReferenceValue = value;

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform FindChild(Transform parent, string name) =>
            parent.GetComponentsInChildren<Transform>(true).FirstOrDefault(child => child.name == name)
            ?? throw new InvalidOperationException($"[Watcher] The model has no bone {name}.");
    }
}
