using UnityEngine;

namespace Features.MenuModule.Scripts.Background {
    // Keeps the rocks behind the main menu alive: each one turns slowly around its own axis and sways around the spot
    // it was placed at, so it never leaves the view. Only a picture: no physics, no network.
    public sealed class MenuAsteroidDrift : MonoBehaviour {
        [SerializeField] private Transform[] _rocks;
        [Tooltip("How fast a rock turns, degrees a second: from, to.")]
        [SerializeField] private Vector2 _spinDegreesPerSecond = new Vector2(4f, 12f);
        [Tooltip("How far a rock sways from its spot, metres: from, to.")]
        [SerializeField] private Vector2 _swayDistance = new Vector2(0.4f, 1.2f);
        [Tooltip("How long one sway there and back takes, seconds: from, to.")]
        [SerializeField] private Vector2 _swaySeconds = new Vector2(9f, 18f);

        private RockMotion[] _motions;
        private float _time;

        private void Awake() {
            _motions = new RockMotion[_rocks.Length];
            for (int i = 0; i < _rocks.Length; i++)
                _motions[i] = CreateMotion(_rocks[i]);
        }

        private void Update() {
            _time += Time.deltaTime;
            for (int i = 0; i < _rocks.Length; i++) {
                RockMotion motion = _motions[i];
                float sway = Mathf.Sin(_time * motion.SwayRadiansPerSecond + motion.SwayPhase);
                _rocks[i].SetLocalPositionAndRotation(
                    motion.Spot + motion.Sway * sway,
                    Quaternion.AngleAxis(_time * motion.SpinDegreesPerSecond % 360f, motion.SpinAxis) * motion.Facing);
            }
        }

        private RockMotion CreateMotion(Transform rock) => new RockMotion(
            rock.localPosition,
            rock.localRotation,
            Random.onUnitSphere,
            Random.Range(_spinDegreesPerSecond.x, _spinDegreesPerSecond.y),
            Random.onUnitSphere * Random.Range(_swayDistance.x, _swayDistance.y),
            Mathf.PI * 2f / Random.Range(_swaySeconds.x, _swaySeconds.y),
            Random.Range(0f, Mathf.PI * 2f));
    }
}
