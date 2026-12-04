namespace Features.MeteorModule.Scripts.Core {
    // A meteor as a weapon target id: the top byte marks a meteor (field rocks 0xF1, pirates 0x9A, the debug dummy
    // 0xDE), then the shower id (32 bits) and the meteor's index in the shower (16 bits).
    public static class MeteorTargetIds {
        private const int TAG_SHIFT = 56;
        private const ulong TAG = 0x3EUL << TAG_SHIFT;
        private const ulong TAG_MASK = 0xFFUL << TAG_SHIFT;
        private const int SHOWER_SHIFT = 16;
        private const ulong SHOWER_MASK = 0xFFFFFFFFUL;
        private const ulong INDEX_MASK = 0xFFFFUL;

        public static ulong Pack(int showerId, int index) =>
            TAG | (((ulong)(uint)showerId & SHOWER_MASK) << SHOWER_SHIFT) | ((ulong)index & INDEX_MASK);

        public static bool TryUnpack(ulong targetId, out int showerId, out int index) {
            showerId = 0;
            index = 0;
            if ((targetId & TAG_MASK) != TAG)
                return false;

            showerId = (int)(uint)((targetId >> SHOWER_SHIFT) & SHOWER_MASK);
            index = (int)(targetId & INDEX_MASK);
            return true;
        }
    }
}
