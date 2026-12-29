namespace Features.DebugModule.Contracts {
    // Editor / development builds only: a small window that tells the tester something for a few seconds and takes no clicks.
    public interface IDebugNotices {
        public void Show(string text);
    }
}
