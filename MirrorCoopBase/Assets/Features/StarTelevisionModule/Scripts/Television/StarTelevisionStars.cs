using System;
using System.Collections.Generic;
using Features.StarTelevisionModule.Search;
using UnityEngine;

namespace Features.StarTelevisionModule.Television {
    // The count on the screen: a star for every constellation to find, the found ones lit. A star that lights up swells for a moment.
    public sealed class StarTelevisionStars : MonoBehaviour {
        [SerializeField] private StarSearch _search;
        [SerializeField] private Renderer[] _stars = Array.Empty<Renderer>();
        [SerializeField] private Material _lit;
        [SerializeField] private Material _unlit;
        [Tooltip("Between two stars, metres.")]
        [SerializeField, Min(0f)] private float _spacing = 0.36f;
        [SerializeField, Min(0.01f)] private float _swellSeconds = 0.6f;
        [SerializeField, Min(0f)] private float _swell = 0.7f;

        private float[] _litSeconds;
        private Vector3 _scale;

        private void Awake() {
            _litSeconds = new float[_stars.Length];
            _scale = _stars[0].transform.localScale;
        }

        private void LateUpdate() {
            IReadOnlyList<StarSearchEntry> entries = _search.Entries;
            int found = 0;
            foreach (StarSearchEntry entry in entries)
                found += entry.IsFound ? 1 : 0;

            for (int i = 0; i < _stars.Length; i++)
                Show(i, entries.Count, i < found);
        }

        private void Show(int place, int count, bool isLit) {
            Renderer star = _stars[place];
            star.gameObject.SetActive(place < count);
            star.sharedMaterial = isLit ? _lit : _unlit;
            _litSeconds[place] = isLit ? _litSeconds[place] + Time.deltaTime : 0f;
            float swell = isLit ? Mathf.Sin(Mathf.Clamp01(_litSeconds[place] / _swellSeconds) * Mathf.PI) * _swell : 0f;
            star.transform.localPosition = new Vector3((place - (count - 1) * 0.5f) * _spacing, 0f, 0f);
            star.transform.localRotation = Quaternion.Euler(0f, 14f * Mathf.Sin(Time.time * 1.1f + place), 0f);
            star.transform.localScale = _scale * (1f + swell);
        }
    }
}
