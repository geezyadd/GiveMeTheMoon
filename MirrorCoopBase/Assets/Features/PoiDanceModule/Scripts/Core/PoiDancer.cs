namespace Features.PoiDanceModule.Core {
    // One player as the server sees them this step: alive, on the dance floor, on their feet (not knocked down, not
    // seated), and their emote (from the body packets: whether it is readable, whether it plays now, which one).
    public readonly struct PoiDancer {
        public string Key { get; }
        public bool IsAlive { get; }
        public bool IsOnFloor { get; }
        public bool IsOnFeet { get; }
        public bool IsEmoteAvailable { get; }
        public bool IsEmoting { get; }
        public int EmoteIndex { get; }

        public PoiDancer(string key, bool isAlive, bool isOnFloor, bool isOnFeet, bool isEmoteAvailable, bool isEmoting, int emoteIndex) {
            Key = key;
            IsAlive = isAlive;
            IsOnFloor = isOnFloor;
            IsOnFeet = isOnFeet;
            IsEmoteAvailable = isEmoteAvailable;
            IsEmoting = isEmoting;
            EmoteIndex = emoteIndex;
        }
    }
}
