using UnityEditor;
using UnityEngine;

namespace Features.UiThemeModule.Editor {
    // Tools/UI/Apply UI theme: writes the project's UiTheme into every prefab that has ThemedGraphic components.
    public static class UiThemeApplier {
        private const string MENU_PATH = "Tools/UI/Apply UI theme";
        private const string NO_THEME_MESSAGE = "[UiTheme] No UiTheme asset in the project.";

        [MenuItem(MENU_PATH)]
        public static void ApplyToAllPrefabs() {
            UiTheme theme = FindTheme();
            if (theme == null) {
                Debug.LogError(NO_THEME_MESSAGE);
                return;
            }

            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Features" })) {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset == null || asset.GetComponentInChildren<ThemedGraphic>(true) == null)
                    continue;

                GameObject root = PrefabUtility.LoadPrefabContents(path);
                foreach (ThemedGraphic themed in root.GetComponentsInChildren<ThemedGraphic>(true))
                    themed.Apply(theme);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
                changed++;
            }

            Debug.Log($"[UiTheme] Applied '{theme.name}' to {changed} prefabs.");
        }

        public static UiTheme FindTheme() {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(UiTheme));
            return guids.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<UiTheme>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}
