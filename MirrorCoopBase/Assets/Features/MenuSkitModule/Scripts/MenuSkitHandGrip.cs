using System;
using UnityEngine;

namespace Features.MenuSkitModule {
    // Holds a model's hands at given places, however the body moves between them: the arms bend and straighten as if they
    // carried it. For a model without physics (a copy of a ragdoll's bones), after the bones have been copied.
    [DefaultExecutionOrder(50)]
    public sealed class MenuSkitHandGrip : MonoBehaviour {
        [Serializable]
        private sealed class Arm {
            public Transform Upper;
            public Transform Fore;
            public Transform Hand;
            public Transform MiddleFinger;
            public Transform IndexFinger;
            public Transform LittleFinger;
            [Tooltip("Where the wrist is held: z along the fingers, y out of the back of the hand.")]
            public Transform Grip;
            [Tooltip("Where the elbow points, in the space of the grip's parent.")]
            public Vector3 Elbow;
            public bool IsRight;

            [NonSerialized] public Quaternion HandInGrip;
        }

        [SerializeField] private Arm _left;
        [SerializeField] private Arm _right;
        [Tooltip("How much the hand holds its place, keyed by the timeline.")]
        [SerializeField, Range(0f, 1f)] private float _leftWeight;
        [SerializeField, Range(0f, 1f)] private float _rightWeight;

        private void Awake() {
            RememberHand(_left);
            RememberHand(_right);
        }

        private void LateUpdate() {
            Hold(_left, _leftWeight);
            Hold(_right, _rightWeight);
        }

        private static void RememberHand(Arm arm) {
            Vector3 fingers = arm.MiddleFinger.position - arm.Hand.position;
            Vector3 back = Vector3.Cross(fingers, arm.IndexFinger.position - arm.LittleFinger.position);
            if (arm.IsRight)
                back = -back;
            arm.HandInGrip = Quaternion.Inverse(Quaternion.LookRotation(fingers, back)) * arm.Hand.rotation;
        }

        private static void Hold(Arm arm, float weight) {
            if (weight <= 0f)
                return;

            Quaternion handTurn = Quaternion.Slerp(arm.Hand.rotation, arm.Grip.rotation * arm.HandInGrip, weight);
            Vector3 shoulder = arm.Upper.position;
            Vector3 toHand = Vector3.Lerp(arm.Hand.position, arm.Grip.position, weight) - shoulder;
            Vector3 elbowSide = Vector3.Slerp(
                (arm.Fore.position - shoulder).normalized, arm.Grip.parent.TransformDirection(arm.Elbow).normalized, weight);
            Vector3 elbow = shoulder + ElbowOffset(toHand, elbowSide,
                Vector3.Distance(shoulder, arm.Fore.position), Vector3.Distance(arm.Fore.position, arm.Hand.position), out Vector3 wrist);

            Point(arm.Upper, arm.Fore, elbow);
            Point(arm.Fore, arm.Hand, shoulder + wrist);
            arm.Hand.rotation = handTurn;
        }

        // Two bones of these lengths from the shoulder to the hand; a hand too far away is reached for with a straight arm.
        private static Vector3 ElbowOffset(Vector3 toHand, Vector3 elbowSide, float upper, float fore, out Vector3 wrist) {
            float distance = Mathf.Clamp(toHand.magnitude, Mathf.Abs(upper - fore) * 1.01f, (upper + fore) * 0.999f);
            Vector3 along = toHand.normalized;
            wrist = along * distance;
            float reach = (upper * upper - fore * fore + distance * distance) / (2f * distance);
            float bend = Mathf.Sqrt(Mathf.Max(0f, upper * upper - reach * reach));
            return along * reach + Vector3.ProjectOnPlane(elbowSide, along).normalized * bend;
        }

        private static void Point(Transform bone, Transform next, Vector3 place) =>
            bone.rotation = Quaternion.FromToRotation(next.position - bone.position, place - bone.position) * bone.rotation;
    }
}
