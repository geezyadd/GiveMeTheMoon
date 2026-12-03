namespace Features.MeteorModule.Scripts.Network {
    // Listens for the server's meteor showers on this client. Mirror clears client handlers when a client stops, so
    // the handlers are registered again each time a client starts (GameCore calls this on ClientStarted).
    public interface IMeteorNetworkChannel {
        public void RegisterForClient();
    }
}
