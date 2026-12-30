using System.Collections.Generic;
using System.Linq;
using Features.DiveModule;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.ShopModule.Scripts.Configurations;
using UnityEditor;
using UnityEngine;

namespace Features.ShopModule.Editor {
    // The sectors' inspector with the balance told over it: what every sector holds, what its goods cost and when they open.
    [CustomEditor(typeof(DiveSectorsConfiguration))]
    public sealed class DiveSectorsConfigurationEditor : UnityEditor.Editor {
        private const float LEAST_SPARE = 0.1f;
        private const float MOST_SPARE = 0.5f;

        private int _players = 1;
        private List<SectorBudget> _budgets;

        public override void OnInspectorGUI() {
            DrawBudgets();
            EditorGUILayout.Space();
            EditorGUI.BeginChangeCheck();
            DrawDefaultInspector();
            if (EditorGUI.EndChangeCheck())
                _budgets = null;
        }

        private void DrawBudgets() {
            EditorGUILayout.LabelField("Balance", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            _players = EditorGUILayout.IntSlider("Players", _players, 1, 4);
            if (EditorGUI.EndChangeCheck())
                _budgets = null;
            if (GUILayout.Button("Count"))
                _budgets = Count();
            if (_budgets == null) {
                EditorGUILayout.HelpBox("Press Count to lay the field out and hold it against the shop's prices.", MessageType.Info);
                return;
            }

            foreach (SectorBudget budget in _budgets)
                DrawBudget(budget);
        }

        private static void DrawBudget(SectorBudget budget) {
            bool isOff = budget.Spare < LEAST_SPARE || budget.Spare > MOST_SPARE || budget.Steps.Any(step => step.IsReachable == false);
            string text = $"{budget.Name}\nMoney {budget.Money:0} in {budget.RockCount:0} rocks, goods cost {budget.GoodsPrice}, " +
                $"spare {budget.Spare * 100f:0}%, experience {budget.Experience:0}";
            foreach (SectorBudget.StepBudget step in budget.Steps)
                text += step.IsReachable
                    ? $"\nTier {step.Tier} at experience {step.Experience}, about {step.MoneyEarned:0} earned: {step.Goods}"
                    : $"\nTier {step.Tier} at experience {step.Experience}, MORE THAN THE FIELD HOLDS: {step.Goods}";
            EditorGUILayout.HelpBox(text, isOff ? MessageType.Warning : MessageType.None);
        }

        private List<SectorBudget> Count() =>
            new SectorBudgetCounter(LoadAll<DiveAsteroidFieldConfiguration>().Single(), (DiveSectorsConfiguration)target,
                LoadAll<DiveProgressConfiguration>().Single(), LoadAll<ShopTreeDefinition>()).Count(_players);

        private static IEnumerable<T> LoadAll<T>() where T : Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
    }
}
