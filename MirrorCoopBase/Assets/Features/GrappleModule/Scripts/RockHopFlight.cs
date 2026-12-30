using UnityEngine;

namespace Features.GrappleModule {
    // The flight of a hop to a near rock: at an even speed over a set time, so the leap from one leg onto the other is seen.
    // A body already flying faster than that keeps its speed. The owner's peer, each physics step.
    public sealed class RockHopFlight {
        // Late to its spot, the body still gets there within this, seconds.
        private const float LastSeconds = 0.04f;
        // Something keeps it from its spot: the plant's own hold takes over this long after the flight's time.
        private const float LateSeconds = 0.04f;
        private const float ArrivedDistance = 0.1f;

        private double _hook = double.NaN;
        private double _begunHook = double.NaN;
        private float _speedAtHook;
        private float _secondsLeft;
        private bool _isOver;

        // This hook's hop has come to the rock.
        public bool HasComeDown => _isOver && _begunHook.Equals(_hook);

        // Every step, before the rope pulls too: how fast the body was when this hook came.
        public void Follow(double hook, float speed) {
            if (hook.Equals(_hook))
                return;

            _hook = hook;
            _speedAtHook = speed;
        }

        // The acceleration that keeps the body on the flight; false once this hook's flight is over.
        public bool TryStep(Vector3 toSpot, Vector3 velocity, Vector3 spotVelocity, float hopSeconds, float maxAcceleration,
            float deltaTime, out Vector3 acceleration) {
            if (_begunHook.Equals(_hook) == false) {
                _begunHook = _hook;
                _isOver = false;
                _secondsLeft = Mathf.Min(hopSeconds, toSpot.magnitude / Mathf.Max(_speedAtHook, 0.01f));
            }

            acceleration = Vector3.zero;
            _isOver |= toSpot.magnitude <= ArrivedDistance || _secondsLeft < -LateSeconds;
            if (_isOver)
                return false;

            Vector3 wanted = spotVelocity + toSpot / Mathf.Max(_secondsLeft, LastSeconds);
            _secondsLeft -= deltaTime;
            acceleration = Vector3.ClampMagnitude((wanted - velocity) / deltaTime, maxAcceleration);
            return true;
        }

        // How long the rest of such a flight takes, told by the body alone, so every peer can.
        public static float SecondsLeft(float distance, float closingSpeed, float hopSeconds) =>
            Mathf.Min(hopSeconds, distance / Mathf.Max(closingSpeed, 0.01f));
    }
}
