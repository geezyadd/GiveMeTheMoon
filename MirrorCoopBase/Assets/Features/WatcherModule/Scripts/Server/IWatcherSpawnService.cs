namespace Features.WatcherModule.Server {
    public interface IWatcherSpawnService {
        public bool ServerSpawnSwarm(int count);
        public void ServerRemoveAll();
    }
}
