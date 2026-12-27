using Features.GrappleModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The rope that pulls the player into the plane: drawn like their own one (GrappleLine), it holds nothing.
    public sealed class PlaneBoardingRope {
        private readonly LineRenderer _line;
        private readonly GrappleConfiguration _configuration;
        private readonly GrappleLineMotion _motion;

        public PlaneBoardingRope(LineRenderer line, GrappleConfiguration configuration) {
            _line = line;
            _configuration = configuration;
            _motion = new GrappleLineMotion(configuration);
            _line.useWorldSpace = true;
            _line.positionCount = configuration.LinePoints;
        }

        public void Hide() =>
            _line.enabled = false;

        public void Draw(Vector3 from, Vector3 to) {
            if (_line.enabled == false) {
                _line.enabled = true;
                _motion.Hook(Time.time);
            }

            Vector3 along = to - from;
            _motion.Advance(Time.time, 0f, along.magnitude, false);
            Vector3 end = Vector3.Lerp(from, to, _motion.Reach);
            Vector3 sagDirection = GrappleLineShape.SagDirection(along, _motion.SwayDegrees);
            Vector3 waveDirection = Vector3.Cross(along.normalized, sagDirection);
            int count = _line.positionCount;
            for (int i = 0; i < count; i++)
                _line.SetPosition(i, GrappleLineShape.Point(from, end, (float)i / (count - 1), sagDirection, _motion.Sag,
                    waveDirection, _motion.Wave, _configuration.LineWaveBends, _motion.WavePhase));
        }
    }
}
