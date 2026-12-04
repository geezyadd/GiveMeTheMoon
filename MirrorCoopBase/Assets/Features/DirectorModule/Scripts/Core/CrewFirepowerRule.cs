using System.Collections.Generic;

namespace Features.DirectorModule.Scripts.Core {
    // One person fires one weapon at a time: the crew's damage per second is the strongest weapons, as many as there are
    // players able to fire (living and on board). A lone player with a turret and a pistol counts only the turret.
    public static class CrewFirepowerRule {
        public static float Calculate(IReadOnlyList<float> weapons, int shooters, List<float> buffer) {
            buffer.Clear();
            for (int i = 0; i < weapons.Count; i++)
                buffer.Add(weapons[i]);

            buffer.Sort((left, right) => right.CompareTo(left));
            float total = 0f;
            for (int i = 0; i < buffer.Count && i < shooters; i++)
                total += buffer[i];

            return total;
        }
    }
}
