using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Features.MenuSkitModule {
    // Changes a ragdoll dancer's dance together with the camera: at a cut the body stands in the new dance at once, as in a
    // film where the next shot was taken later, instead of being thrown from one pose into the other on screen.
    // Before the pose sampler, so the new dance is sampled in the same physics step.
    [DefaultExecutionOrder(-96)]
    public sealed class MenuSkitDancerCuts : MonoBehaviour {
        [Serializable]
        private struct Cut {
            [Tooltip("When, seconds of the skit.")]
            [Min(0f)] public float Time;
            [Tooltip("The animator state that is danced from then on.")]
            public string State;
        }

        [SerializeField] private PlayableDirector _director;
        [SerializeField] private Animator _animator;
        [SerializeField] private MenuSkitDancerFollower _follower;
        [SerializeField] private Cut[] _cuts = Array.Empty<Cut>();

        private int _next;

        private void FixedUpdate() {
            if (_next >= _cuts.Length || _director.time < _cuts[_next].Time)
                return;

            // As far into the dance as the skit already is: a skit may begin after a cut's time.
            _animator.PlayInFixedTime(_cuts[_next].State, 0, (float)_director.time - _cuts[_next].Time);
            _follower.TakeNextPose();
            _next++;
        }
    }
}
