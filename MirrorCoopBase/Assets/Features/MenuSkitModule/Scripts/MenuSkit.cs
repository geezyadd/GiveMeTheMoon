using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Features.MenuSkitModule {
    // One programme of the television behind the main menu: a timeline with its actors and props, placed in the camera's space.
    public sealed class MenuSkit : MonoBehaviour {
        [SerializeField] private PlayableDirector _director;
        [Tooltip("The programme's own television; it begins and ends where the standing one is.")]
        [SerializeField] private Transform _television;
        [SerializeField] private MenuSkitActor[] _actors = new MenuSkitActor[0];
        [Tooltip("The part of the timeline that is played, seconds: from (the screen is switched on), to (only static again).")]
        [SerializeField] private Vector2 _span = new Vector2(0f, 10f);

        public bool IsOver => _director.state != PlayState.Playing || _director.time >= _span.y;
        public Transform Television => _television;
        public IReadOnlyList<MenuSkitActor> Actors => _actors;

        // The first frame is evaluated at once, so nobody is seen standing where the prefab has them.
        public void Play() {
            _director.time = _span.x;
            _director.Evaluate();
            _director.Play();
        }
    }
}
