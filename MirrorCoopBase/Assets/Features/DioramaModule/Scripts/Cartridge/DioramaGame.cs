using System;
using Features.DioramaModule.Level;
using Features.DioramaModule.Stand;
using UnityEngine;

namespace Features.DioramaModule.Cartridge {
    // One game of a console: the cartridge that starts it, the stand with its level and where the level is won.
    [Serializable]
    public sealed class DioramaGame {
        [SerializeField] private DioramaCartridge _cartridge;
        [SerializeField] private DioramaStand _stand;
        [SerializeField] private DioramaGoal _goal;

        public DioramaCartridge Cartridge => _cartridge;
        public DioramaStand Stand => _stand;
        public DioramaGoal Goal => _goal;
    }
}
