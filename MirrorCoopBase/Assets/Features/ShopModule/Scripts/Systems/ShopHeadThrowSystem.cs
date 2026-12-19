using System.Collections.Generic;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // Every physics step the item gets the speed that brings it to the head in the time left, so it always hits; on its
    // way it collides with nothing. At the head it bounces back toward the window and is a loose item again.
    public sealed class ShopHeadThrowSystem : IShopHeadThrowSystem, IFixedTickable {
        private readonly List<Flight> _flights = new();
        private readonly ShopKioskConfiguration _configuration;

        public ShopHeadThrowSystem(ShopKioskConfiguration configuration) =>
            _configuration = configuration;

        public bool TrySteer(Rigidbody item, IShopThrowCatcher catcher) {
            if (item == null || catcher == null || catcher.TryGetHead(out Vector3 head) == false ||
                (head - item.position).magnitude > _configuration.ThrowHeadMostDistance)
                return false;

            item.detectCollisions = false;
            _flights.Add(new Flight(item, catcher, Time.fixedTime + _configuration.ThrowSeconds));
            return true;
        }

        public void FixedTick() {
            for (int i = _flights.Count - 1; i >= 0; i--)
                if (Steer(_flights[i]) == false)
                    _flights.RemoveAt(i);
        }

        // False once the flight is over.
        private bool Steer(in Flight flight) {
            Rigidbody item = flight.Item;
            // Gone with the scene, or already in a hand, which set its physics.
            if (item == null || item.isKinematic)
                return false;

            if (flight.Catcher.TryGetHead(out Vector3 head) == false) {
                item.detectCollisions = true;
                return false;
            }

            float secondsLeft = flight.HitTime - Time.fixedTime;
            Vector3 toHead = head - item.position;
            if (secondsLeft > Time.fixedDeltaTime && toHead.magnitude > _configuration.ThrowHitDistance) {
                item.linearVelocity = ShopThrowPath.Velocity(item.position, head, secondsLeft, Physics.gravity);
                return true;
            }

            Hit(flight, head, toHead);
            return false;
        }

        private void Hit(in Flight flight, Vector3 head, Vector3 toHead) {
            Rigidbody item = flight.Item;
            Vector3 direction = toHead.normalized;
            Vector3 velocity = direction * item.linearVelocity.magnitude;
            item.position = head - direction * _configuration.ThrowHitDistance;
            item.linearVelocity = ShopThrowPath.Bounce(direction, _configuration.ThrowBounceSpeed);
            item.detectCollisions = true;
            flight.Catcher.ServerTakeThrowHit(velocity);
        }

        private readonly struct Flight {
            public readonly Rigidbody Item;
            public readonly IShopThrowCatcher Catcher;
            public readonly float HitTime;

            public Flight(Rigidbody item, IShopThrowCatcher catcher, float hitTime) {
                Item = item;
                Catcher = catcher;
                HitTime = hitTime;
            }
        }
    }
}
