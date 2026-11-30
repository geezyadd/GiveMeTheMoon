using System.Collections.Generic;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Network;
using Features.GrabModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using Features.SonarModule.Contracts;
using Mirror;
using UnityEditor;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // Builds contract data in memory for a test, through the serialized fields as the inspector would, and destroys
    // it all afterwards.
    public sealed class ContractTestAssets {
        private readonly List<Object> _created = new();

        public void DestroyAll() {
            foreach (Object asset in _created)
                Object.DestroyImmediate(asset);

            _created.Clear();
        }

        public PoiVariantDefinition CreateVariant(string id) {
            HintDefinition hint = Create<HintDefinition>(id + "_hint", ("_id", id + "_hint"), ("_text", "A hint."));
            HintPoolDefinition pool = Create<HintPoolDefinition>(id + "_pool", ("_id", id + "_pool"));
            SetWeightedList(pool, "_hints", new Object[] { hint }, new[] { 1f });
            HintPickupObjectiveDefinition objective = Create<HintPickupObjectiveDefinition>(id + "_objective", ("_id", id + "_objective"));
            SetReference(objective, "_hintPool", pool);
            PoiVariantDefinition variant = Create<PoiVariantDefinition>(id, ("_id", id));
            SetReference(variant, "_objective", objective);
            SetReference(variant, "_platformPrefab", CreatePlatform(id + "_platform"));
            SetReference(variant, "_sonarKind", Create<SonarContactKind>(id + "_open", ("_id", id + "_open")));
            SetReference(variant, "_doneSonarKind", Create<SonarContactKind>(id + "_done", ("_id", id + "_done")));
            return variant;
        }

        // A parcel crate as the validator wants it: a NetworkIdentity, a Grabbable and a ContractParcel.
        public GameObject CreateParcelPrefab(string name) {
            GameObject crate = new(name, typeof(NetworkIdentity), typeof(Grabbable), typeof(ContractParcel));
            _created.Add(crate);
            return crate;
        }

        // A platform as the validator wants it: a NetworkIdentity and a ContractPoiPlatform with its overboard area.
        public GameObject CreatePlatform(string name) {
            GameObject platform = new(name, typeof(NetworkIdentity), typeof(OverboardArea), typeof(ContractPoiPlatform));
            _created.Add(platform);
            SetReference(platform.GetComponent<ContractPoiPlatform>(), "_area", platform.GetComponent<OverboardArea>());
            return platform;
        }

        public ContractDefinition CreateContract(string id, long reward, PoiVariantDefinition variant) {
            ContractDefinition contract = Create<ContractDefinition>(id, ("_id", id), ("_displayName", id));
            SerializedObject serialized = new(contract);
            serialized.FindProperty("_reward").longValue = reward;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            SetWeightedList(contract, "_poiVariants", new Object[] { variant }, new[] { 1f });
            SetReference(contract, "_parcelPointVariant", variant);
            ParcelDefinition parcel = Create<ParcelDefinition>(id + "_parcel", ("_id", id + "_parcel"));
            SetReference(parcel, "_prefab", CreateParcelPrefab(id + "_crate"));
            SetReference(contract, "_parcel", parcel);
            SetReference(contract, "_deliveryTarget", Create<StationReceiverDeliveryTargetDefinition>(id + "_target", ("_id", id + "_target")));
            return contract;
        }

        public ContractTierCatalog CreateCatalog(params ContractTierSpec[] tiers) {
            ContractTierCatalog catalog = Create<ContractTierCatalog>("catalog");
            SerializedObject serialized = new(catalog);
            SerializedProperty list = serialized.FindProperty("_tiers");
            list.arraySize = tiers.Length;
            for (int i = 0; i < tiers.Length; i++)
                WriteTier(list.GetArrayElementAtIndex(i), tiers[i]);

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        public T Create<T>(string name, params (string field, string value)[] strings) where T : ScriptableObject {
            T asset = ScriptableObject.CreateInstance<T>();
            asset.name = name;
            _created.Add(asset);
            SerializedObject serialized = new(asset);
            foreach ((string field, string value) in strings)
                serialized.FindProperty(field).stringValue = value;

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }

        public static void SetReference(Object asset, string field, Object value) {
            SerializedObject serialized = new(asset);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetInt(Object asset, string path, int value) {
            SerializedObject serialized = new(asset);
            serialized.FindProperty(path).intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetBool(Object asset, string path, bool value) {
            SerializedObject serialized = new(asset);
            serialized.FindProperty(path).boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFloat(Object asset, string path, float value) {
            SerializedObject serialized = new(asset);
            serialized.FindProperty(path).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetReferenceList(Object asset, string field, Object[] items) {
            SerializedObject serialized = new(asset);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetWeightedList(Object asset, string field, Object[] items, float[] weights) {
            SerializedObject serialized = new(asset);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("_item").objectReferenceValue = items[i];
                entry.FindPropertyRelative("_weight").floatValue = weights[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteTier(SerializedProperty tier, ContractTierSpec spec) {
            tier.FindPropertyRelative("_minLoopIndex").intValue = spec.MinLoopIndex;
            tier.FindPropertyRelative("_offerCount._min").intValue = spec.MinOffers;
            tier.FindPropertyRelative("_offerCount._max").intValue = spec.MaxOffers;
            tier.FindPropertyRelative("_rewardMultiplier").floatValue = spec.RewardMultiplier;
            SerializedProperty contracts = tier.FindPropertyRelative("_contracts");
            contracts.arraySize = spec.Contracts.Length;
            for (int i = 0; i < spec.Contracts.Length; i++) {
                contracts.GetArrayElementAtIndex(i).FindPropertyRelative("_item").objectReferenceValue = spec.Contracts[i];
                contracts.GetArrayElementAtIndex(i).FindPropertyRelative("_weight").floatValue = 1f;
            }
        }
    }
}
