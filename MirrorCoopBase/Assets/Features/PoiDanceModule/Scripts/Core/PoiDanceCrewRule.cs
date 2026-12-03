using System.Collections.Generic;

namespace Features.PoiDanceModule.Core {
    // What the dance asks of the crew: every live player on the floor to start, and at a round's end the right dance
    // playing on every one of the round's dancers.
    public sealed class PoiDanceCrewRule {
        public int CountAlive(IReadOnlyList<PoiDancer> dancers) {
            int alive = 0;
            for (int i = 0; i < dancers.Count; i++) {
                if (dancers[i].IsAlive)
                    alive++;
            }

            return alive;
        }

        public int CountAliveOnFloor(IReadOnlyList<PoiDancer> dancers) {
            int onFloor = 0;
            for (int i = 0; i < dancers.Count; i++) {
                if (dancers[i].IsAlive && dancers[i].IsOnFloor)
                    onFloor++;
            }

            return onFloor;
        }

        public bool IsEveryoneOnFloor(IReadOnlyList<PoiDancer> dancers) {
            int alive = CountAlive(dancers);
            return alive > 0 && CountAliveOnFloor(dancers) == alive;
        }

        public bool IsEveryoneUpOnFloor(IReadOnlyList<PoiDancer> dancers) {
            if (IsEveryoneOnFloor(dancers) == false)
                return false;

            for (int i = 0; i < dancers.Count; i++) {
                if (dancers[i].IsAlive && dancers[i].IsOnFeet == false)
                    return false;
            }

            return true;
        }

        // On the floor, on the feet, and the dance plays now: the last emote alone is not enough, it may have ended.
        public bool IsDancing(PoiDancer dancer, int danceIndex) =>
            dancer.IsAlive && dancer.IsOnFloor && dancer.IsOnFeet && dancer.IsEmoteAvailable && dancer.IsEmoting
            && dancer.EmoteIndex == danceIndex;
    }
}
