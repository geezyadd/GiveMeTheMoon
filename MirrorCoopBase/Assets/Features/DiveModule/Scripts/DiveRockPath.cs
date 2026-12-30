using System;
using System.Collections.Generic;
using Features.DiveModule.Pooling;
using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // The rocks that lead from the players' start to the field: big crystal rocks a rope's flight apart, every so many
    // of them a bigger one to head for. They are not there until the planet blows up: the server throws them out of the
    // blast, one a physics step (all at once would stop the frame), and each flies to its place. The peers see them by
    // their network bodies, so a late joiner does too.
    public sealed class DiveRockPath : MonoBehaviour {
        [SerializeField] private DiveAsteroidSpawner _spawner;
        [SerializeField] private Transform _start;
        [Tooltip("How far from the field's centre the path ends, metres: just outside the field's outer radius.")]
        [SerializeField, Min(0f)] private float _endDistance = 205f;
        [SerializeField] private DiveRockPathShape _shape;
        [Tooltip("The size class of the path's rocks: a heavy one, or the ropes pull the path apart.")]
        [SerializeField] private string _rockClass = "Crystal T3";
        [SerializeField] private string _landmarkClass = "Crystal T4";
        [Tooltip("Every such rock of the path is a landmark.")]
        [SerializeField, Min(1)] private int _landmarkEvery = 5;
        [Header("Out of the blast")]
        [Tooltip("How far from the field's centre a rock starts, metres: outside the field, inside the planet.")]
        [SerializeField, Min(0f)] private float _burstDistance = 230f;
        [Tooltip("How far off the way to its place a rock starts: 0 none, 1 anywhere around the field.")]
        [SerializeField, Range(0f, 1f)] private float _burstSpread = 0.25f;
        [Tooltip("How long a rock flies to its place, seconds: a random time in this range.")]
        [SerializeField] private Vector2 _flySeconds = new(9f, 13f);
        [Tooltip("How far a rock turns on its way.")]
        [SerializeField, Min(0f)] private float _flyTurnDegrees = 720f;

        private readonly List<DiveAsteroidPlacement> _placements = new();
        private readonly List<DiveRockFlight> _flights = new();
        private readonly List<DiveRockTicket> _rocks = new();
        private Vector3 _centre;
        private int _launched;

        private void Awake() =>
            _launched = int.MaxValue;

        private void FixedUpdate() {
            if (NetworkServer.active == false)
                return;

            if (_launched < _placements.Count)
                Launch(_placements[_launched++]);
            for (int i = _flights.Count - 1; i >= 0; i--)
                if (_flights[i].Advance(Time.fixedDeltaTime) == false)
                    _flights.RemoveAt(i);
        }

        // Picks the rocks' places; none is thrown yet.
        public void LayOut(DiveAsteroidFieldConfiguration configuration, Vector3 fieldCentre,
            Func<Vector3, float, bool> isFree) {
            _placements.Clear();
            _centre = fieldCentre;
            var random = new System.Random(configuration.Seed);
            Vector3 start = _start.position;
            Vector3 end = fieldCentre + (start - fieldCentre).normalized * _endDistance;
            List<Vector3> points = DiveRockPathLayout.Build(start, end, _shape, random);
            for (int i = 0; i < points.Count; i++) {
                int classIndex = IndexOf(configuration, (i + 1) % _landmarkEvery == 0 ? _landmarkClass : _rockClass);
                DiveAsteroidSizeClass sizeClass = configuration.SizeClasses[classIndex];
                float size = Mathf.Lerp(sizeClass.MinSize, sizeClass.MaxSize, (float)random.NextDouble());
                Quaternion rotation = Quaternion.Euler(random.Next(360), random.Next(360), random.Next(360));
                if (isFree(points[i], size * 0.5f + configuration.MinGap))
                    _placements.Add(new DiveAsteroidPlacement(points[i], size, rotation, 0, classIndex));
            }
        }

        // The planet blew up: the rocks fly out of it. Nothing on a client.
        public void FlyIn() {
            if (NetworkServer.active)
                _launched = 0;
        }

        // The planet is back: the path is gone. Nothing on a client.
        public void Remove() {
            _launched = int.MaxValue;
            _flights.Clear();
            foreach (DiveRockTicket ticket in _rocks)
                if (ticket.IsThere && NetworkServer.active)
                    _spawner.ServerRemove(ticket.Rock);
            _rocks.Clear();
        }

        private void Launch(DiveAsteroidPlacement placement) {
            Vector3 direction = Vector3.Slerp((placement.Position - _centre).normalized,
                UnityEngine.Random.onUnitSphere, _burstSpread);
            Vector3 burst = _centre + direction * _burstDistance;
            Rigidbody body = _spawner.ServerSpawn(new DiveAsteroidPlacement(burst, placement.Size, placement.Rotation,
                placement.ShapeIndex, placement.SizeClassIndex));
            if (body == null)
                return;

            // The path keeps its rocks to take them away again.
            var rock = body.GetComponent<DiveAsteroidHealth>();
            rock.Rest.ServerKeepAsObject();
            _rocks.Add(new DiveRockTicket(rock));
            _flights.Add(new DiveRockFlight(body, new Pose(placement.Position, placement.Rotation),
                UnityEngine.Random.onUnitSphere, _flyTurnDegrees, UnityEngine.Random.Range(_flySeconds.x, _flySeconds.y)));
        }

        private static int IndexOf(DiveAsteroidFieldConfiguration configuration, string className) {
            int index = Array.FindIndex(configuration.SizeClasses, sizeClass => sizeClass.Name == className);
            return index >= 0 ? index : throw new ArgumentException($"No rock size class named '{className}'.");
        }
    }
}
