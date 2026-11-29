using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.ContractModule.Scripts.Core {
    // The ids met while checking the catalog, per kind of asset: one asset may be reached many times, two assets of
    // one kind may not share an id.
    public sealed class ContractAssetIds {
        private readonly Dictionary<Type, Dictionary<string, Object>> _idsByKind = new();

        // False when this asset was already checked.
        public bool Register(Object asset, string id, string owner) {
            if (string.IsNullOrEmpty(id))
                throw new InvalidOperationException($"{owner}: {asset.name} has no id.");

            Dictionary<string, Object> ids = ReadIds(asset.GetType());
            if (ids.TryGetValue(id, out Object known) == false) {
                ids.Add(id, asset);
                return true;
            }

            if (known == asset)
                return false;

            throw new InvalidOperationException($"{owner}: the id '{id}' is used by both {known.name} and {asset.name}.");
        }

        private Dictionary<string, Object> ReadIds(Type kind) {
            Type key = ReadKindRoot(kind);
            if (_idsByKind.TryGetValue(key, out Dictionary<string, Object> ids))
                return ids;

            ids = new Dictionary<string, Object>(StringComparer.Ordinal);
            _idsByKind.Add(key, ids);
            return ids;
        }

        // Subtypes of one abstract definition (objectives, delivery targets) share one id space.
        private static Type ReadKindRoot(Type kind) {
            Type root = kind;
            while (root.BaseType != null && root.BaseType != typeof(ScriptableObject))
                root = root.BaseType;

            return root;
        }
    }
}
