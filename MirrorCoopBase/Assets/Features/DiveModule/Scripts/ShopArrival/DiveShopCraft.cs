using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.ShopArrival {
    // The trader's van as something that flies: not there at first, then in the air, where nothing can touch it, then
    // standing in its place and open. Its place is where the scene has it.
    public sealed class DiveShopCraft : MonoBehaviour {
        [Tooltip("The van; its place in the scene is where it lands, its forward is its nose.")]
        [SerializeField] private Transform _van;
        [Tooltip("What flies along: the seller, the counter, the crystal receiver.")]
        [SerializeField] private Transform[] _riders = Array.Empty<Transform>();
        [Tooltip("Off until the shop stands: buying crystals.")]
        [SerializeField] private Behaviour[] _trade = Array.Empty<Behaviour>();
        [Tooltip("The smoke behind the van; it comes only while the van flies.")]
        [SerializeField] private ParticleSystem[] _trails = Array.Empty<ParticleSystem>();

        private Collider[] _solids;
        private Pose[] _seats;

        public Pose Place { get; private set; }

        private void Awake() {
            Place = new Pose(_van.position, _van.rotation);
            _solids = FindSolids();
            _seats = Array.ConvertAll(_riders, SeatOf);
            SetThere(false);
            SetOpen(false);
        }

        // Call it once the van is where the flight starts: the smoke comes from there.
        public void TakeOff() {
            SetThere(true);
            foreach (ParticleSystem trail in _trails)
                trail.Play(true);
        }

        public void MoveTo(Pose pose) {
            _van.SetPositionAndRotation(pose.position, pose.rotation);
            for (int i = 0; i < _riders.Length; i++)
                _riders[i].SetPositionAndRotation(pose.position + pose.rotation * _seats[i].position,
                    pose.rotation * _seats[i].rotation);
        }

        // The smoke already behind it stays and fades.
        public void Land() {
            SetThere(true);
            MoveTo(Place);
            foreach (ParticleSystem trail in _trails)
                trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            SetOpen(true);
        }

        // A rider may stand beside this object, not under it: it is as solid as the van.
        private Collider[] FindSolids() {
            List<Collider> solids = new(GetComponentsInChildren<Collider>(true));
            foreach (Transform rider in _riders)
                solids.AddRange(rider.GetComponentsInChildren<Collider>(true));
            return solids.ToArray();
        }

        private Pose SeatOf(Transform rider) {
            Quaternion toVan = Quaternion.Inverse(Place.rotation);
            return new Pose(toVan * (rider.position - Place.position), toVan * rider.rotation);
        }

        private void SetThere(bool isThere) {
            _van.gameObject.SetActive(isThere);
            foreach (Transform rider in _riders)
                rider.gameObject.SetActive(isThere);
        }

        private void SetOpen(bool isOpen) {
            foreach (Collider solid in _solids)
                solid.enabled = isOpen;
            foreach (Behaviour trade in _trade)
                trade.enabled = isOpen;
        }
    }
}
