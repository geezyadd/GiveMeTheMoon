using UnityEngine;

namespace Features.StarTelevisionModule.Television {
    // The cartridge as the television has it: one behind the glass in the studio, which the screen shows, and its twin at
    // the television in the very same place. The twin is hidden by the set until it is through the glass.
    public sealed class StarTelevisionCartridge : MonoBehaviour {
        [SerializeField] private StarTelevision _television;
        [Tooltip("The middle of the glass, z out of the screen, not scaled.")]
        [SerializeField] private Transform _glass;
        [Tooltip("The same place in the studio.")]
        [SerializeField] private Transform _studioGlass;
        [SerializeField] private Transform _twin;
        [SerializeField] private Transform _studioCartridge;
        [Tooltip("Where it lies in the end: the pose of the real cartridge on the island.")]
        [SerializeField] private Transform _landing;

        private Pose _from;

        private void LateUpdate() {
            bool isComingOut = _television.IsComingOut;
            bool isShown = _television.IsCartridgeOnScreen;
            _twin.gameObject.SetActive(isComingOut);
            _studioCartridge.gameObject.SetActive(isShown);
            if (isShown == false)
                return;

            if (isComingOut == false)
                _from = _television.Motion.Hang(Time.time);
            Pose pose = isComingOut ? _television.Motion.Sample(_from, Landing(), _television.OutSeconds) : _from;
            Place(_studioCartridge, _studioGlass, pose);
            Place(_twin, _glass, pose);
        }

        private Pose Landing() =>
            new(_glass.InverseTransformPoint(_landing.position), Quaternion.Inverse(_glass.rotation) * _landing.rotation);

        private static void Place(Transform cartridge, Transform frame, Pose pose) =>
            cartridge.SetPositionAndRotation(frame.TransformPoint(pose.position), frame.rotation * pose.rotation);
    }
}
