namespace Features.ShopModule.Scripts.Core {
    // One ship socket that can take the bought module: what it holds now and that module's price.
    public readonly struct ShopModuleSlot {
        public readonly bool Occupied;
        public readonly string ModuleId;
        public readonly long Price;

        public ShopModuleSlot(bool occupied, string moduleId, long price) {
            Occupied = occupied;
            ModuleId = moduleId;
            Price = price;
        }
    }
}
