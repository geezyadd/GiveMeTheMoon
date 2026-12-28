using UnityEngine;

namespace Features.DiveModule.Opening {
    // How much of the far field this peer sees. The blast of the planet passes the field's rocks and would leave them
    // standing still, so they are out of sight for the whole opening shot and grow in once it is over. With no shot (a
    // run that starts at the shop, a player who comes later) they are there at once. The shadows in the light behind the
    // rocks (BackdropSunRays.shader) come with them: the planet and its flying remains would draw lines across the shot.
    public sealed class DiveFieldReveal : MonoBehaviour {
        // 1: the light behind the rocks has no shadows and rays, 0: all of them (also where nobody sets it: menu, lobby).
        private static readonly int STREAKS_HIDDEN = Shader.PropertyToID("_DiveStreaksHidden");

        [SerializeField] private DiveOpening _opening;
        [Tooltip("How long the far rocks take to grow to their size after the opening shot, seconds.")]
        [SerializeField, Min(0.01f)] private float _growSeconds = 3f;

        private bool _isShotSeen;
        private float _seconds;

        // 0 hidden, 1 at their full size.
        public float Share { get; private set; }

        private void OnEnable() =>
            Shader.SetGlobalFloat(STREAKS_HIDDEN, 1f - Share);

        private void OnDisable() =>
            Shader.SetGlobalFloat(STREAKS_HIDDEN, 0f);

        private void Update() {
            _isShotSeen |= _opening.IsShotOn;
            if (_opening.IsOver == false)
                return;

            _seconds += Time.deltaTime;
            Share = _isShotSeen ? Mathf.SmoothStep(0f, 1f, _seconds / _growSeconds) : 1f;
            Shader.SetGlobalFloat(STREAKS_HIDDEN, 1f - Share);
            enabled = Share < 1f;
        }
    }
}
