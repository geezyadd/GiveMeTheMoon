namespace Features.ShopModule.Scripts.Core {
    public interface ICrewWallet {
        public long Balance { get; }
        // Which hand weapons of the shop's list the crew has bought, a bit each (ShopHandWeaponsBought).
        public int HandWeaponsBought { get; }
        // Server: the hand weapon of this index in the shop's list was bought.
        public void ServerRecordHandWeapon(int index);
        public bool ServerTrySpend(long amount);
        // Server: adds income (a popped target balloon's reward) to the crew balance.
        public void ServerEarn(long amount);
        // Server: a module bought at the station of this index (the ship run's loop index); a new station forgets the
        // last one's purchases.
        public void ServerRecordPurchase(string moduleId, int stationIndex);
        // Server: strikes off one purchase of the module at this station; false when there is none (it sells for half).
        public bool ServerTakeBoughtHere(string moduleId, int stationIndex);
    }
}
