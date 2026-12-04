using System.Collections.Generic;
using Features.ActiveRagdollModule;
using Features.ActiveRagdollModule.Editor;
using Features.TargetModule;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.View;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.TentacleModule.Editor {
    // Builds the tentacles' assets from the PLACEHOLDER source prefab: the base prefab every kind shares, an active ragdoll
    // (a profile with one limb per spline bone, baked: rigidbodies, capsules and joints; the pose sampler with the chain
    // IK built into the animator's graph and the pose follower; every segment solid on layer FieldRock, a weapon
    // target and a part of the slap Target); its variants, one per kind with the kind's own component (Tentacle_Anchor:
    // TentacleAnchorGrip, Tentacle_Grabber: TentacleGrabberHand), and the configuration (Addressables Configurations)
    // that points at them. Run again after the source changes. "Build Tentacle Variants" keeps the base as it is (tuned
    // by hand) and only makes the missing variants and points the configuration at them.
    public static class TentacleAssetsBuilder {
        private const string ROOT = "Assets/Features/TentacleModule/GameResources/";
        private const string SOURCE_PATH = ROOT + "Placeholder/Tentacle_Source.prefab";
        private const string BASE_PATH = ROOT + "Placeholder/Tentacle_Base.prefab";
        private const string ANCHOR_PATH = ROOT + "Placeholder/Tentacle_Anchor.prefab";
        private const string GRABBER_PATH = ROOT + "Placeholder/Tentacle_Grabber.prefab";
        private const string CONFIGURATION_PATH = ROOT + "Configurations/TentacleConfiguration_Default.asset";
        private const string CONFIGURATION_GROUP = "Configurations";
        private const string BONE_PREFIX = "spline_def_";
        private const string PROFILE_PATH = ROOT + "Placeholder/TentacleRagdollProfile.asset";
        private const string GRABBER_PROFILE_PATH = ROOT + "Placeholder/TentacleGrabberRagdollProfile.asset";
        // The grabber whips a player around fast: a segment may roll this little about its bone against the one before
        // it, or the segments wind up and the skin flattens into a ribbon.
        private const float GRABBER_TWIST_LIMIT_DEGREES = 8f;
        // The void it grows out of, on its root point (a third-party effect, placed as a nested prefab).
        private const string ANCHOR_EFFECT_PATH = "Assets/Global/Packages/Solodream/BlackHoleEffect/Prefab/BlackHole.prefab";
        private const float ANCHOR_EFFECT_SCALE = 8f;
        private const string ANCHOR_EFFECT_SWIRL = "Swirl";
        private const int BONE_COUNT = 16;
        private const float SEGMENT_ROOT_MASS = 40f;
        private const float SEGMENT_TIP_MASS = 8f;
        private const float SEGMENT_ROOT_SPRING = 6000f;
        private const float SEGMENT_TIP_SPRING = 1500f;
        private const float SEGMENT_ROOT_RADIUS = 0.6f;
        private const float SEGMENT_TIP_RADIUS = 0.18f;
        private const float RADIUS_MULTIPLIER = 1.3f;
        private const float JOINT_LIMIT_DEGREES = 60f;
        private const string AIM_BONE = "spline_def_14.x";
        private const string HIT_LAYER = "FieldRock";

        [MenuItem("Tools/Tentacle/Build Tentacle Assets")]
        public static void Build() {
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(SOURCE_PATH);
            if (source == null) {
                Debug.LogError($"[Tentacle] No source prefab at {SOURCE_PATH}.");
                return;
            }

            TentacleBody prefab = BuildPrefab(source);
            if (prefab != null)
                BuildVariantsOf(prefab.gameObject, true);

            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Tentacle/Build Tentacle Variants")]
        public static void BuildVariants() {
            GameObject basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BASE_PATH);
            if (basePrefab == null) {
                Debug.LogError($"[Tentacle] No base prefab at {BASE_PATH}: run Build Tentacle Assets.");
                return;
            }

            BuildVariantsOf(basePrefab, false);
            AssetDatabase.SaveAssets();
        }

        // A rebuilt base gets new variants (the old ones may point at objects that are gone); otherwise a variant that
        // is already there is kept with its overrides.
        private static void BuildVariantsOf(GameObject basePrefab, bool isRebuilt) {
            TentacleAnchorGrip anchor = BuildVariant<TentacleAnchorGrip>(basePrefab, ANCHOR_PATH, isRebuilt);
            TentacleGrabberHand grabber = BuildVariant<TentacleGrabberHand>(basePrefab, GRABBER_PATH, isRebuilt);
            if (anchor != null && grabber != null)
                BuildConfiguration(anchor, grabber);
        }

        private static T BuildVariant<T>(GameObject basePrefab, string path, bool isRebuilt) where T : MonoBehaviour {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!isRebuilt && existing != null && PrefabUtility.GetCorrespondingObjectFromSource(existing) == basePrefab
                && existing.TryGetComponent(out T kept))
                return kept;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            instance.name = System.IO.Path.GetFileNameWithoutExtension(path);
            try {
                T part = instance.AddComponent<T>();
                SetReference(part, "_body", instance.GetComponent<TentacleBody>());
                if (part is TentacleGrabberHand)
                    TuneGrabber(instance);

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, path);
                Debug.Log($"[Tentacle] Built the variant {path} of {basePrefab.name}.");
                return saved.GetComponent<T>();
            } finally {
                Object.DestroyImmediate(instance);
            }
        }

        private static TentacleBody BuildPrefab(GameObject source) {
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(source);
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            root.name = "Tentacle_Base";
            try {
                Animator animator = root.GetComponentInChildren<Animator>();
                Transform aim = Find(root.transform, AIM_BONE);
                List<Transform> bones = ChainBones(root.transform);
                if (animator == null || bones.Count < 2) {
                    Debug.LogError("[Tentacle] The source has no Animator or no spline bones.");
                    return null;
                }

                Transform ikTarget = new GameObject("IKTarget").transform;
                ikTarget.SetParent(root.transform, false);
                ikTarget.position = bones[bones.Count - 1].position;

                GameObject rigObject = new("Rig");
                rigObject.transform.SetParent(animator.transform, false);
                Rig rig = rigObject.AddComponent<Rig>();
                GameObject chainObject = new("ChainIK");
                chainObject.transform.SetParent(rigObject.transform, false);
                ChainIKConstraint chain = chainObject.AddComponent<ChainIKConstraint>();
                chain.data.root = bones[0];
                chain.data.tip = bones[bones.Count - 1];
                chain.data.target = ikTarget;
                chain.data.chainRotationWeight = 1f;
                chain.data.tipRotationWeight = 0f;
                chain.data.maxIterations = 15;
                chain.data.tolerance = 0.001f;

                // The pose sampler builds the rig into the animator's graph: the builder itself stays off.
                RigBuilder rigBuilder = animator.gameObject.AddComponent<RigBuilder>();
                rigBuilder.layers.Clear();
                rigBuilder.layers.Add(new RigLayer(rig, true));
                rigBuilder.enabled = false;

                RagdollBody body = root.AddComponent<RagdollBody>();
                SetReference(body, "_profile", BuildProfile(root.transform, bones));
                RagdollBodyBaker.Bake(body);
                AnimatedPoseSampler sampler = root.AddComponent<AnimatedPoseSampler>();
                SetReference(sampler, "_animator", animator);
                SetReference(sampler, "_rig", rigBuilder);
                root.AddComponent<AnimatedPoseFollower>();

                int layer = LayerMask.NameToLayer(HIT_LAYER);
                List<TentacleHitbox> hitboxes = new();
                List<Rigidbody> parts = new();
                foreach (RagdollLimb limb in body.Limbs) {
                    limb.Rigidbody.useGravity = false;
                    parts.Add(limb.Rigidbody);
                    if (layer >= 0)
                        limb.gameObject.layer = layer;

                    CapsuleCollider capsule = limb.GetComponent<CapsuleCollider>();
                    if (capsule == null)
                        continue;

                    TentacleHitbox hitbox = limb.gameObject.AddComponent<TentacleHitbox>();
                    SetReference(hitbox, "_collider", capsule);
                    hitboxes.Add(hitbox);
                }

                body.Root.Rigidbody.isKinematic = true;

                Target target = root.AddComponent<Target>();
                SerializedObject targetObject = new(target);
                targetObject.FindProperty("_aimPoint").objectReferenceValue = aim != null ? aim : bones[bones.Count - 1];
                targetObject.FindProperty("_onlyWhileSimulated").boolValue = false;
                SerializedProperty partList = targetObject.FindProperty("_parts");
                partList.arraySize = parts.Count;
                for (int i = 0; i < parts.Count; i++)
                    partList.GetArrayElementAtIndex(i).objectReferenceValue = parts[i];

                targetObject.ApplyModifiedPropertiesWithoutUndo();

                TentacleBody tentacle = root.AddComponent<TentacleBody>();
                SerializedObject bodyObject = new(tentacle);
                bodyObject.FindProperty("_animator").objectReferenceValue = animator;
                bodyObject.FindProperty("_body").objectReferenceValue = body;
                bodyObject.FindProperty("_sampler").objectReferenceValue = sampler;
                bodyObject.FindProperty("_rig").objectReferenceValue = rig;
                bodyObject.FindProperty("_ikTarget").objectReferenceValue = ikTarget;
                bodyObject.FindProperty("_target").objectReferenceValue = target;
                SerializedProperty list = bodyObject.FindProperty("_hitboxes");
                list.arraySize = hitboxes.Count;
                for (int i = 0; i < hitboxes.Count; i++)
                    list.GetArrayElementAtIndex(i).objectReferenceValue = hitboxes[i];

                bodyObject.ApplyModifiedPropertiesWithoutUndo();
                bodyObject.FindProperty("_anchorEffect").objectReferenceValue = AddAnchorEffect(root.transform, bones[0].position);
                bodyObject.ApplyModifiedPropertiesWithoutUndo();
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, BASE_PATH);
                Debug.Log($"[Tentacle] Built {BASE_PATH} ({body.Limbs.Count} ragdoll segments, {hitboxes.Count} hitboxes).");
                return saved.GetComponent<TentacleBody>();
            } finally {
                Object.DestroyImmediate(root);
            }
        }

        // The effect is only a look: its colliders are removed and its swirl drawn last (overrides on the nested prefab,
        // the pack stays as it is).
        private static Transform AddAnchorEffect(Transform root, Vector3 rootPoint) {
            GameObject effectAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ANCHOR_EFFECT_PATH);
            if (effectAsset == null) {
                Debug.LogWarning($"[Tentacle] No anchor effect at {ANCHOR_EFFECT_PATH}: the tentacle is built without it.");
                return null;
            }

            GameObject effect = (GameObject)PrefabUtility.InstantiatePrefab(effectAsset, root);
            effect.name = "AnchorEffect";
            effect.transform.position = rootPoint;
            effect.transform.localRotation = Quaternion.identity;
            effect.transform.localScale = Vector3.one * ANCHOR_EFFECT_SCALE;
            foreach (Collider collider in effect.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(collider);

            // Its Distortion quad paints the opaque scene over whatever is behind it: the Swirl (the purple bands) has to
            // be drawn after it, or it is wiped out. Both are transparent at the same spot, so their order is otherwise
            // left to chance.
            Transform swirl = effect.transform.Find(ANCHOR_EFFECT_SWIRL);
            if (swirl != null && swirl.TryGetComponent(out Renderer swirlRenderer))
                swirlRenderer.sortingOrder = 1;

            return effect.transform;
        }

        // One limb per spline bone, the first to the last: heavy so a player pushes it but cannot throw it, thick at the
        // root and thin at the tip like the mesh.
        // A profile that is already there with one limb per bone is kept as it is (tuned by hand), only its bone paths
        // are refreshed; a missing or mismatched one gets the defaults.
        private static RagdollBodyProfile BuildProfile(Transform root, List<Transform> bones) {
            RagdollBodyProfile profile = AssetDatabase.LoadAssetAtPath<RagdollBodyProfile>(PROFILE_PATH);
            if (profile == null) {
                profile = ScriptableObject.CreateInstance<RagdollBodyProfile>();
                AssetDatabase.CreateAsset(profile, PROFILE_PATH);
            } else if (profile.Limbs.Count == bones.Count) {
                for (int i = 0; i < bones.Count; i++) {
                    profile.Limbs[i].BonePath = AnimationUtility.CalculateTransformPath(bones[i], root);
                    profile.Limbs[i].EndBonePath = i + 1 < bones.Count ? AnimationUtility.CalculateTransformPath(bones[i + 1], root) : string.Empty;
                }

                EditorUtility.SetDirty(profile);
                return profile;
            }

            profile.Limbs.Clear();
            for (int i = 0; i < bones.Count; i++) {
                float t = bones.Count > 1 ? i / (float)(bones.Count - 1) : 0f;
                profile.Limbs.Add(new RagdollLimbProfile {
                    BonePath = AnimationUtility.CalculateTransformPath(bones[i], root),
                    EndBonePath = i + 1 < bones.Count ? AnimationUtility.CalculateTransformPath(bones[i + 1], root) : string.Empty,
                    Mass = Mathf.Lerp(SEGMENT_ROOT_MASS, SEGMENT_TIP_MASS, t),
                    DriveSpring = Mathf.Lerp(SEGMENT_ROOT_SPRING, SEGMENT_TIP_SPRING, t),
                    Radius = Mathf.Lerp(SEGMENT_ROOT_RADIUS, SEGMENT_TIP_RADIUS, t),
                    FallbackLength = 0.6f
                });
            }

            SerializedObject serialized = new(profile);
            serialized.FindProperty("_radiusMultiplier").floatValue = RADIUS_MULTIPLIER;
            serialized.FindProperty("_angularLimit").floatValue = JOINT_LIMIT_DEGREES;
            serialized.FindProperty("_angularDamping").floatValue = 2f;
            serialized.FindProperty("_poseForce").floatValue = 120f;
            serialized.FindProperty("_poseDamping").floatValue = 10f;
            serialized.FindProperty("_poseTorque").floatValue = 20f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);
            return profile;
        }

        // The grabber's body: its own profile (the base one without the pose torque) and its joints' twist limited.
        // The pose torque turns every segment toward its animated world axes; the animated chain is rolled against the
        // physical one (the base stays rolled about 37 degrees) and, while the chain IK swings the tip around, kinked,
        // so the torque winds the segments up past their joint limits and the skin flattens. Without it the joint drives
        // still bend the chain into the pose.
        public static void TuneGrabber(GameObject grabber) {
            RagdollBody body = grabber.GetComponentInChildren<RagdollBody>(true);
            RagdollBodyProfile baseProfile = AssetDatabase.LoadAssetAtPath<RagdollBodyProfile>(PROFILE_PATH);
            if (body == null || baseProfile == null) {
                Debug.LogError($"[Tentacle] No ragdoll body on {grabber.name} or no profile at {PROFILE_PATH}.");
                return;
            }

            RagdollBodyProfile profile = AssetDatabase.LoadAssetAtPath<RagdollBodyProfile>(GRABBER_PROFILE_PATH);
            if (profile == null) {
                profile = Object.Instantiate(baseProfile);
                AssetDatabase.CreateAsset(profile, GRABBER_PROFILE_PATH);
            } else {
                EditorUtility.CopySerialized(baseProfile, profile);
                profile.name = System.IO.Path.GetFileNameWithoutExtension(GRABBER_PROFILE_PATH);
            }

            SerializedObject serializedProfile = new(profile);
            serializedProfile.FindProperty("_poseTorque").floatValue = 0f;
            serializedProfile.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);
            SetReference(body, "_profile", profile);

            foreach (ConfigurableJoint joint in grabber.GetComponentsInChildren<ConfigurableJoint>(true)) {
                joint.angularYLimit = new SoftJointLimit { limit = GRABBER_TWIST_LIMIT_DEGREES };
                EditorUtility.SetDirty(joint);
            }
        }

        private static List<Transform> ChainBones(Transform root) {
            List<Transform> bones = new();
            for (int i = 1; i <= BONE_COUNT; i++) {
                Transform bone = Find(root, $"{BONE_PREFIX}{i:00}.x");
                if (bone == null)
                    break;

                bones.Add(bone);
            }

            return bones;
        }

        private static void BuildConfiguration(TentacleAnchorGrip anchor, TentacleGrabberHand grabber) {
            TentacleConfiguration configuration = AssetDatabase.LoadAssetAtPath<TentacleConfiguration>(CONFIGURATION_PATH);
            if (configuration == null) {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CONFIGURATION_PATH));
                configuration = ScriptableObject.CreateInstance<TentacleConfiguration>();
                AssetDatabase.CreateAsset(configuration, CONFIGURATION_PATH);
            }

            SetReference(configuration, "_anchorPrefab", anchor);
            SetReference(configuration, "_grabberPrefab", grabber);
            EditorUtility.SetDirty(configuration);

            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            AddressableAssetGroup group = settings != null ? settings.FindGroup(CONFIGURATION_GROUP) : null;
            if (group == null) {
                Debug.LogError($"[Tentacle] No Addressables group {CONFIGURATION_GROUP}.");
                return;
            }

            AddressableAssetEntry entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(CONFIGURATION_PATH), group);
            entry.address = System.IO.Path.GetFileNameWithoutExtension(CONFIGURATION_PATH);
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
            Debug.Log($"[Tentacle] Configuration {CONFIGURATION_PATH} in Addressables {CONFIGURATION_GROUP}.");
        }

        private static void SetReference(Object owner, string field, Object value) {
            SerializedObject serialized = new(owner);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform Find(Transform parent, string name) {
            foreach (Transform child in parent.GetComponentsInChildren<Transform>(true)) {
                if (child.name == name)
                    return child;
            }

            return null;
        }
    }
}
