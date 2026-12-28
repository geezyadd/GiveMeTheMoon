using UnityEngine;

namespace Features.PlaneModule.Yellow.Note {
    // The note's way from the plane to the place it hangs at: fast off the plane, slower and slower, and there it stays.
    public static class YellowPlaneNoteMotion {
        public static Vector3 PlaceAt(Vector3 from, Vector3 to, float seconds, float flightSeconds) {
            float left = 1f - Mathf.Clamp01(seconds / flightSeconds);
            return Vector3.Lerp(to, from, left * left * left);
        }
    }
}
