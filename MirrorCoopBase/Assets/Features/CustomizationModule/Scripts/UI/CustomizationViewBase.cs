using System;
using System.Collections.Generic;
using Features.MvpModule;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.UI {
    public abstract class CustomizationViewBase : ViewBehaviour {
        public event Action<int> OnSkinSwatchClicked;
        public event Action<int> OnSuitSwatchClicked;
        public event Action<Color> OnSkinCustomColorChanged;
        public event Action<Color> OnSuitCustomColorChanged;
        public event Action OnCloseClicked;

        public abstract void SetSkinPalette(IReadOnlyList<Color> palette);
        public abstract void SetSuitPalette(IReadOnlyList<Color> palette);
        // swatchIndex < 0: the colour is a custom one, no swatch is marked.
        public abstract void ShowSkinChoice(Color color, int swatchIndex);
        public abstract void ShowSuitChoice(Color color, int swatchIndex);
        // The picture the preview hero wears on the chest (the player's Steam avatar).
        public abstract void ShowPortrait(Texture2D portrait);

        protected void InvokeSkinSwatchClicked(int index) =>
            OnSkinSwatchClicked?.Invoke(index);

        protected void InvokeSuitSwatchClicked(int index) =>
            OnSuitSwatchClicked?.Invoke(index);

        protected void InvokeSkinCustomColorChanged(Color color) =>
            OnSkinCustomColorChanged?.Invoke(color);

        protected void InvokeSuitCustomColorChanged(Color color) =>
            OnSuitCustomColorChanged?.Invoke(color);

        protected void InvokeCloseClicked() =>
            OnCloseClicked?.Invoke();
    }
}
