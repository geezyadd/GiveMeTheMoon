using Features.GrabModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.GrabModule.Editor.Tests {
    public sealed class HoveredInteractableModelTests {
        [Test]
        public void WhenHoveredObjectIsDestroyed_ThenClearingItIsReported() {
            HoveredInteractableModel model = new();
            GameObject hovered = new(nameof(HoveredInteractableModelTests));
            model.SetPlainObject(hovered.AddComponent<BoxCollider>());
            int changes = 0;
            model.OnHoverChanged += () => changes++;

            Object.DestroyImmediate(hovered);
            model.Clear();

            Assert.AreEqual(1, changes);
            Assert.IsFalse(model.TryGetCurrent(out _, out _));
        }
    }
}
