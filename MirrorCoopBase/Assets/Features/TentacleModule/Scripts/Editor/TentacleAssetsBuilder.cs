using Features.TargetModule;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.View;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Features.TentacleModule.Editor {
    // Builds the anchor tentacle's assets from the PLACEHOLDER source prefab: the tentacle prefab (chain IK from the
    // first spline bone to the last, a weapon trigger on every spline bone on layer FieldRock, a slap Target near the
    // tip) and the configuration (Addressables Configurations) that points at it. Run again after the source changes.
    public static class TentacleAssetsBuilder {
        private const string ROOT = "Assets/Features/TentacleModule/GameResources/";
        private const string SOURCE_PATH = ROOT + "Placeholder/Tentacle_Source.prefab";
        private const string PREFAB_PATH = ROOT + "Placeholder/Tentacle_Anchor.prefab";
        private const string CONFIGURATION_PATH = ROOT + "Configurations/TentacleConfiguration_Default.asset";
        private const string CONFIGURATION_GROUP = "Configurations";
        private const string BONE_PREFIX = "spline_def_";
        private const string FIRST_BONE = "spline_def_01.x";
        private const string LAST_BONE = "spline_def_16.x";
        private const string AIM_BONE = "spline_def_14.x";
        private const string HIT_LAYER = "FieldRock";
        private const float HITBOX_RADIUS = 0.6f;

        [MenuItem("Tools/Tentacle/Build Tentacle Assets")]
        public static void Build() {
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(SOURCE_PATH);
            if (source == null) {
                Debug.LogError($"[Tentacle] No source prefab at {SOURCE_PATH}.");
                return;
            }

            TentacleBody prefab = BuildPrefab(source);
            if (prefab != null)
                BuildConfiguration(prefab);

            AssetDatabase.SaveAssets();
        }

        private static TentacleBody BuildPrefab(GameObject source) {
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(source);
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            root.name = "Tentacle_Anchor";
            try {
                Animator animator = root.GetComponentInChildren<Animator>();
                Transform first = Find(root.transform, FIRST_BONE);
                Transform last = Find(root.transform, LAST_BONE);
                Transform aim = Find(root.transform, AIM_BONE);
                if (animator == null || first == null || last == null) {
                    Debug.LogError("[Tentacle] The source has no Animator or no spline bones.");
                    return null;
                }

                Transform ikTarget = new GameObject("IKTarget").transform;
                ikTarget.SetParent(root.transform, false);
                ikTarget.position = last.position;

                GameObject rigObject = new("Rig");
                rigObject.transform.SetParent(animator.transform, false);
                Rig rig = rigObject.AddComponent<Rig>();
                GameObject chainObject = new("ChainIK");
                chainObject.transform.SetParent(rigObject.transform, false);
                ChainIKConstraint chain = chainObject.AddComponent<ChainIKConstraint>();
                chain.data.root = first;
                chain.data.tip = last;
                chain.data.target = ikTarget;
                chain.data.chainRotationWeight = 1f;
                chain.data.tipRotationWeight = 0f;
                chain.data.maxIterations = 15;
                chain.data.tolerance = 0.001f;

                RigBuilder builder = animator.gameObject.AddComponent<RigBuilder>();
                builder.layers.Clear();
                builder.layers.Add(new RigLayer(rig, true));

                int layer = LayerMask.NameToLayer(HIT_LAYER);
                var hitboxes = new System.Collections.Generic.List<TentacleHitbox>();
                foreach (Transform bone in root.GetComponentsInChildren<Transform>(true)) {
                    if (!bone.name.StartsWith(BONE_PREFIX))
                        continue;

                    SphereCollider sphere = bone.gameObject.AddComponent<SphereCollider>();
                    sphere.isTrigger = true;
                    sphere.radius = HITBOX_RADIUS / Mathf.Max(0.0001f, bone.lossyScale.x);
                    sphere.enabled = false;
                    if (layer >= 0)
                        bone.gameObject.layer = layer;

                    TentacleHitbox hitbox = bone.gameObject.AddComponent<TentacleHitbox>();
                    SetReference(hitbox, "_collider", sphere);
                    hitboxes.Add(hitbox);
                }

                Target target = root.AddComponent<Target>();
                SetReference(target, "_aimPoint", aim != null ? aim : last);
                SerializedObject targetObject = new(target);
                targetObject.FindProperty("_onlyWhileSimulated").boolValue = false;
                targetObject.ApplyModifiedPropertiesWithoutUndo();

                TentacleBody body = root.AddComponent<TentacleBody>();
                SerializedObject bodyObject = new(body);
                bodyObject.FindProperty("_animator").objectReferenceValue = animator;
                bodyObject.FindProperty("_rig").objectReferenceValue = rig;
                bodyObject.FindProperty("_ikTarget").objectReferenceValue = ikTarget;
                bodyObject.FindProperty("_target").objectReferenceValue = target;
                SerializedProperty list = bodyObject.FindProperty("_hitboxes");
                list.arraySize = hitboxes.Count;
                for (int i = 0; i < hitboxes.Count; i++)
                    list.GetArrayElementAtIndex(i).objectReferenceValue = hitboxes[i];

                bodyObject.ApplyModifiedPropertiesWithoutUndo();
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PREFAB_PATH);
                Debug.Log($"[Tentacle] Built {PREFAB_PATH} ({hitboxes.Count} hitboxes).");
                return saved.GetComponent<TentacleBody>();
            } finally {
                Object.DestroyImmediate(root);
            }
        }

        private static void BuildConfiguration(TentacleBody prefab) {
            TentacleConfiguration configuration = AssetDatabase.LoadAssetAtPath<TentacleConfiguration>(CONFIGURATION_PATH);
            if (configuration == null) {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CONFIGURATION_PATH));
                configuration = ScriptableObject.CreateInstance<TentacleConfiguration>();
                AssetDatabase.CreateAsset(configuration, CONFIGURATION_PATH);
            }

            SetReference(configuration, "_prefab", prefab);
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
