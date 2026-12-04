using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Features.CustomizationModule.Scripts.UI {
    // The preview image's drag surface: reports the horizontal drag in screen pixels.
    public sealed class PreviewDragArea : MonoBehaviour, IDragHandler {
        public event Action<float> OnDragged;

        public void OnDrag(PointerEventData eventData) =>
            OnDragged?.Invoke(eventData.delta.x);
    }
}
