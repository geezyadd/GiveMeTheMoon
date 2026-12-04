using Features.CustomizationModule.Scripts.Configurations;
using UnityEditor;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // Builds palette configurations for the tests without an asset on disk.
    public static class TestPaletteConfigurations {
        public static CustomizationPaletteConfiguration Create(Color[] skinColors, Color[] suitColors, Color defaultSkin, Color defaultSuit) {
            CustomizationPaletteConfiguration configuration = ScriptableObject.CreateInstance<CustomizationPaletteConfiguration>();
            SerializedObject serialized = new(configuration);
            Fill(serialized.FindProperty("_skinColors"), skinColors);
            Fill(serialized.FindProperty("_suitColors"), suitColors);
            serialized.FindProperty("_defaultSkinColor").colorValue = defaultSkin;
            serialized.FindProperty("_defaultSuitColor").colorValue = defaultSuit;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return configuration;
        }

        private static void Fill(SerializedProperty property, Color[] colors) {
            property.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++)
                property.GetArrayElementAtIndex(i).colorValue = colors[i];
        }
    }
}
