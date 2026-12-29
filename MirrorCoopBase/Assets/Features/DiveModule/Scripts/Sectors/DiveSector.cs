using System;
using System.Collections.Generic;
using Features.DiveModule.Places;
using UnityEngine;

namespace Features.DiveModule.Sectors {
    // One belt of the field round the platform, a tool of the balance only: nothing in the game shows or closes it. It holds
    // so much money in rocks for every player, and its steps open the goods that money is meant for.
    [Serializable]
    public sealed class DiveSector {
        [Tooltip("A name to tell the sectors apart.")]
        [SerializeField] private string _name;
        [Tooltip("From where to where it reaches, metres from the platform's middle.")]
        [SerializeField] private Vector2 _distance = new(30f, 60f);
        [Tooltip("What all its rocks pay a crew of one, the pieces they fall apart into counted too. Places are added until the sector holds this much. " +
            "Leave a fifth or a quarter over the price of the sector's goods, so nobody has to look for the last rock.")]
        [SerializeField, Min(0)] private int _moneyPerPlayer = 100;
        [Tooltip("Single rocks strewn between the places, for every player; they count into the money.")]
        [SerializeField] private DivePlaceRocks[] _strewnRocks = Array.Empty<DivePlaceRocks>();
        [Tooltip("The kinds of places the rest of the money lies in, added in turn.")]
        [SerializeField] private DivePlaceKind[] _places = Array.Empty<DivePlaceKind>();
        [Tooltip("When the shop gets new goods, in order; every step is the next tier.")]
        [SerializeField] private DiveStockStep[] _stock = Array.Empty<DiveStockStep>();

        public string Name => _name;
        public Vector2 Distance => _distance;
        public int MoneyPerPlayer => _moneyPerPlayer;
        public IReadOnlyList<DivePlaceRocks> StrewnRocks => _strewnRocks;
        public IReadOnlyList<DivePlaceKind> Places => _places;
        public IReadOnlyList<DiveStockStep> Stock => _stock;

        public DiveSector(string name, Vector2 distance, int moneyPerPlayer, DivePlaceRocks[] strewnRocks, DivePlaceKind[] places,
            DiveStockStep[] stock) {
            _name = name;
            _distance = distance;
            _moneyPerPlayer = moneyPerPlayer;
            _strewnRocks = strewnRocks;
            _places = places;
            _stock = stock;
        }
    }
}
