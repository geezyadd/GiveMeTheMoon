namespace Features.ExplosionModule.Stage {
    // The stage standing in the scene now, if any. Local: every peer has the scene's own.
    public sealed class ExplosionStageModel {
        private IExplosionStage _stage;

        public void Set(IExplosionStage stage) =>
            _stage = stage;

        public void Clear(IExplosionStage stage) {
            if (_stage == stage)
                _stage = null;
        }

        public bool TryPlay() {
            if (_stage == null)
                return false;

            _stage.Play();
            return true;
        }
    }
}
