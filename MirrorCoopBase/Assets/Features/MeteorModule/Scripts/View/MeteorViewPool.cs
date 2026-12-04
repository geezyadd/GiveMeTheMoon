using System.Collections.Generic;
using UnityEngine;

namespace Features.MeteorModule.Scripts.View {
    // Meteor views of one prefab, made once and used again under the shower root.
    public sealed class MeteorViewPool<TView> where TView : Component {
        private readonly Stack<TView> _free = new();

        public TView Take(TView prefab, Transform parent) {
            while (_free.Count > 0) {
                TView view = _free.Pop();
                if (view != null)
                    return view;
            }

            TView created = Object.Instantiate(prefab, parent);
            created.gameObject.SetActive(false);
            return created;
        }

        public void Give(TView view) {
            if (view != null)
                _free.Push(view);
        }

        public void Forget() =>
            _free.Clear();
    }
}
