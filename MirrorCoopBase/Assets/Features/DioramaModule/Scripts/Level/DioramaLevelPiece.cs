using Mirror;

namespace Features.DioramaModule.Level {
    // The part of a level the watching player moves: it goes back to where it began for the next run.
    public abstract class DioramaLevelPiece : NetworkBehaviour {
        // Server only.
        public abstract void ServerReturnHome();
    }
}
