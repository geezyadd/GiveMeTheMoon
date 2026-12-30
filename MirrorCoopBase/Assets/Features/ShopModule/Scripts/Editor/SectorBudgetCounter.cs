using System.Collections.Generic;
using System.Linq;
using Features.DiveModule;
using Features.DiveModule.Places;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using UnityEngine;

namespace Features.ShopModule.Editor {
    // Holds the sectors' rocks against the prices of the goods they open. The planes are paid from the same money: a plane
    // opens by its blueprint alone, so it counts to the sector of the first upgrade that waits for the same blueprint, and one
    // with no upgrades of its own to the last sector.
    public sealed class SectorBudgetCounter {
        private const int FIELDS_TO_AVERAGE = 3;

        private readonly DiveAsteroidFieldConfiguration _field;
        private readonly DiveSectorsConfiguration _sectors;
        private readonly DiveProgressConfiguration _progress;
        private readonly List<ShopTreeNode> _goods;

        public SectorBudgetCounter(DiveAsteroidFieldConfiguration field, DiveSectorsConfiguration sectors,
            DiveProgressConfiguration progress, IEnumerable<ShopTreeDefinition> trees) {
            _field = field;
            _sectors = sectors;
            _progress = progress;
            _goods = trees.SelectMany(tree => tree.Nodes).ToList();
        }

        public List<SectorBudget> Count(int players) {
            List<SectorBudget> budgets = CountRocks(players);
            int[] thresholds = _sectors.TierExperience;
            int tier = _progress.StartTier;
            float experienceBefore = 0f;
            float moneyBefore = 0f;
            for (int i = 0; i < budgets.Count; i++) {
                SectorBudget budget = budgets[i];
                // What is there from the start belongs to the first sector.
                if (i == 0)
                    budget.GoodsPrice = PriceOf(_goods.Where(node => TierOf(node) <= _progress.StartTier), players);
                for (int step = 0; step < _sectors.Sectors[i].Stock.Count; step++) {
                    tier++;
                    List<ShopTreeNode> opened = _goods.Where(node => TierOf(node) == tier).ToList();
                    budget.GoodsPrice += PriceOf(opened, players);
                    budget.Steps.Add(new SectorBudget.StepBudget {
                        Tier = tier,
                        Experience = thresholds[tier - _progress.StartTier - 1],
                        Goods = string.Join(", ", opened.Select(node => $"{NameOf(node)} ({PriceOf(node)})"))
                    });
                }
            }

            foreach (SectorBudget budget in budgets) {
                foreach (SectorBudget.StepBudget step in budgets.SelectMany(other => other.Steps)) {
                    if (step.IsReachable || step.Experience > experienceBefore + budget.Experience)
                        continue;

                    step.IsReachable = true;
                    step.MoneyEarned = moneyBefore + budget.Money * (step.Experience - experienceBefore) / budget.Experience;
                }

                experienceBefore += budget.Experience;
                moneyBefore += budget.Money;
            }

            return budgets;
        }

        private List<SectorBudget> CountRocks(int players) {
            List<SectorBudget> budgets = _sectors.Sectors.Select(sector => new SectorBudget { Name = sector.Name }).ToList();
            var layout = new DivePlacesLayout();
            for (int seed = 1; seed <= FIELDS_TO_AVERAGE; seed++) {
                DivePlacesResult result = layout.Build(_field, _sectors, Vector3.zero, 1, seed, players);
                for (int i = 0; i < budgets.Count; i++) {
                    budgets[i].Money += (float)result.SectorMoney[i] / FIELDS_TO_AVERAGE;
                    // One player's even share: everyone learns only from the rocks they hit.
                    budgets[i].Experience += (float)result.SectorExperience[i] / players / FIELDS_TO_AVERAGE;
                    budgets[i].RockCount += (float)result.SectorRocks[i] / FIELDS_TO_AVERAGE;
                }
            }

            return budgets;
        }

        private int TierOf(ShopTreeNode node) =>
            ShopTreeTierRule.TierOf(node, _goods, _progress.StartTier, _progress.StartTier + _sectors.TierExperience.Length);

        // Every player buys their own, but one is enough of what serves the whole crew.
        private static long PriceOf(IEnumerable<ShopTreeNode> nodes, int players) =>
            nodes.Sum(node => PriceOf(node) * (node.IsHandWeapon == false && node.Upgrade.IsCrewWide ? 1 : players));

        private static long PriceOf(ShopTreeNode node) =>
            node.IsHandWeapon ? node.HandWeapon.Price : node.Upgrade.Levels[node.Level].Price;

        private static string NameOf(ShopTreeNode node) =>
            node.IsHandWeapon ? node.HandWeapon.DisplayName : $"{node.Upgrade.DisplayName} {node.Level}";
    }
}
