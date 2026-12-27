using System;
using System.Collections.Generic;
using Features.CustomizationModule.Scripts.Configurations;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.MenuSkitModule {
    // The programmes of the television behind the main menu, one at a time. Between them the standing television shows static;
    // a skit brings its own television, which begins and ends in the same place.
    public sealed class MenuSkitStage : MonoBehaviour {
        [SerializeField] private MenuSkitSlot[] _slots = Array.Empty<MenuSkitSlot>();
        [Tooltip("The television that stands there while nothing is on.")]
        [SerializeField] private Transform _standing;
        [SerializeField] private MenuTelevisionMotion _motion;

        private readonly List<Color> _suitsLeft = new List<Color>();

        private CustomizationPaletteConfiguration _palette;
        private float[] _weights;
        private MenuSkit _playing;
        private int _last = MenuSkitPicker.None;

        public int Count => _slots.Length;

        [Inject]
        private void InjectDependencies(CustomizationPaletteConfiguration palette) =>
            _palette = palette;

        private void Awake() {
            _weights = Array.ConvertAll(_slots, slot => slot.Weight);
            _motion.Take(_standing);
        }

        private void Update() {
            if (_playing != null && _playing.IsOver)
                Stop();
        }

        // Another one than the last time.
        public void PlayRandom() {
            int next = MenuSkitPicker.Pick(_weights, _last, Random.value);
            if (next != MenuSkitPicker.None)
                Play(next);
        }

        // Cuts off the skit that is on.
        public void Play(int index) {
            Stop();
            _last = index;
            _playing = Instantiate(_slots[index].Prefab, transform);
            PaintActors(_playing);
            _playing.Play();
            _standing.gameObject.SetActive(false);
            _motion.Take(_playing.Television);
        }

        private void Stop() {
            if (_playing == null)
                return;

            _standing.gameObject.SetActive(true);
            _motion.Take(_standing);
            // Destroy waits for the frame's end: hidden at once, or the next skit would share a frame with it.
            _playing.gameObject.SetActive(false);
            Destroy(_playing.gameObject);
            _playing = null;
        }

        // Everybody in one skit wears another suit.
        private void PaintActors(MenuSkit skit) {
            if (_palette == null)
                return;

            _suitsLeft.Clear();
            foreach (MenuSkitActor actor in skit.Actors) {
                if (_suitsLeft.Count == 0)
                    _suitsLeft.AddRange(_palette.SuitColors);

                int suit = Random.Range(0, _suitsLeft.Count);
                actor.Paint(_suitsLeft[suit], _palette.SkinColors[Random.Range(0, _palette.SkinColors.Count)]);
                _suitsLeft.RemoveAt(suit);
            }
        }
    }
}
