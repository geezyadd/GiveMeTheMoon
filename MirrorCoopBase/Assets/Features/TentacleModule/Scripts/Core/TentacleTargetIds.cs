namespace Features.TentacleModule.Scripts.Core {
    // A tentacle as a weapon target id: the top byte marks a tentacle (field rocks 0xF1, meteors 0x3E, pirates 0x9A,
    // the debug dummy 0xDE), the low 32 bits are the tentacle's id.
    public static class TentacleTargetIds {
        private const int TAG_SHIFT = 56;
        private const ulong TAG = 0x7EUL << TAG_SHIFT;
        private const ulong TAG_MASK = 0xFFUL << TAG_SHIFT;
        private const ulong ID_MASK = 0xFFFFFFFFUL;

        public static ulong Pack(int id) =>
            TAG | ((ulong)(uint)id & ID_MASK);

        public static bool TryUnpack(ulong targetId, out int id) {
            id = 0;
            if ((targetId & TAG_MASK) != TAG)
                return false;

            id = (int)(uint)(targetId & ID_MASK);
            return true;
        }
    }
}
