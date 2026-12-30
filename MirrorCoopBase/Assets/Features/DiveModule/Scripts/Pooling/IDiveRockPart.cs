namespace Features.DiveModule.Pooling {
    // A component of a rock that remembers something about it. A rock taken from the pool is a new rock: every part goes back
    // to what it was when the rock was first made.
    public interface IDiveRockPart {
        public void ResetToNew();
    }
}
