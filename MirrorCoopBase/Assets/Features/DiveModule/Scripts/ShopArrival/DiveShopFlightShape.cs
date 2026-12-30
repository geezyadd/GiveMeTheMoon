using System;
using UnityEngine;

namespace Features.DiveModule.ShopArrival {
    // The numbers of the shop's flight to its place (DiveShopFlight works it out).
    [Serializable]
    public struct DiveShopFlightShape {
        [Header("The way")]
        [Tooltip("Where it flies in from, metres from its place (world axes).")]
        public Vector3 Start;
        [Tooltip("Bends the curve after the start, metres from its place (world axes).")]
        public Vector3 StartBend;
        [Tooltip("Bends the curve before the place: how far behind it the van lines up, metres.")]
        [Min(0.1f)] public float FinalStraight;
        [Tooltip("How high over the place it still is where it lines up, metres: how steeply it comes down at the end.")]
        [Min(0f)] public float FinalHeight;

        [Header("The speed")]
        [Tooltip("From the start until it stands, seconds.")]
        [Min(0.1f)] public float Seconds;
        [Tooltip("How long of that it brakes, seconds; before, its speed is even.")]
        [Min(0.1f)] public float BrakeSeconds;
        [Tooltip("1 brakes the hardest in the middle of the braking, more: nearer to its end.")]
        [Min(1f)] public float BrakeLate;

        [Header("The weight")]
        [Tooltip("How fast the body sways on its cushion, full swings a second: the less, the heavier it looks.")]
        [Min(0.05f)] public float SwaysPerSecond;
        [Tooltip("How soon the sway dies down: 1 never swings past the middle.")]
        [Range(0.1f, 1f)] public float SwayDamping;
        [Tooltip("How far the nose goes down for every metre a second it loses in a second, degrees.")]
        [Min(0f)] public float NodPerBrake;
        [Tooltip("The nose never goes down much further than this, degrees.")]
        [Min(0.1f)] public float NodMost;
        [Tooltip("How much of the fall the cushion takes up: the body sinks in under its height as the fall stops.")]
        [Range(0f, 1f)] public float SinkShare;
        [Tooltip("It never sinks in much deeper than this, metres.")]
        [Min(0.01f)] public float SinkMost;
        [Tooltip("How far it leans into a turn of 90 degrees a second, degrees.")]
        [Range(0f, 60f)] public float Bank;
        [Tooltip("The sway goes on for this long after it stands, seconds.")]
        [Min(0.1f)] public float SettleSeconds;
    }
}
