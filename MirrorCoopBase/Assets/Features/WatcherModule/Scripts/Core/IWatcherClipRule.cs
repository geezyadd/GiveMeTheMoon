namespace Features.WatcherModule.Core {
    public interface IWatcherClipRule {
        public WatcherClip PickLoop(WatcherActivity activity, float speed, WatcherClip current, float walkSpeed, float runSpeed);
    }
}
