using System.Collections.Generic;
using Features.DiveModule.Props;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.DiveModule.Pooling {
    // The field's rocks that are not in it now, on every peer for itself. Making a rock costs about half a millisecond, and a big
    // one that falls wholly apart needs dozens of them, so a rock that is gone waits here and comes out as the next one of its
    // prefab. It waits a moment first: whoever still held it (a rope, a black hole, a drone) sees that it is gone and lets go.
    public sealed class DiveRockPool {
        private readonly struct Waiting {
            public readonly DiveAsteroid Rock;
            public readonly float FreeFrom;

            public Waiting(DiveAsteroid rock, float freeFrom) {
                Rock = rock;
                FreeFrom = freeFrom;
            }
        }

        private readonly Dictionary<uint, Queue<Waiting>> _waiting = new();
        private readonly List<IDiveRockPart> _parts = new();
        private readonly DiveAsteroidFieldConfiguration _configuration;

        public DiveRockPool(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        // Rocks made ahead, so the first ones to fall apart cost no more than the next.
        public void Prepare(DiveAsteroid prefab, int count, Scene scene) {
            for (int i = 0; i < count; i++) {
                DiveAsteroid rock = Make(prefab, Vector3.zero, Quaternion.identity, scene);
                PutAway(rock, 0f);
            }
        }

        // A rock like a newly made one, not spawned yet. One that waited here is still switched off: the spawn switches it on.
        public DiveAsteroid Take(DiveAsteroid prefab, Vector3 position, Quaternion rotation, float size, Scene scene) {
            DiveAsteroid rock = TryDequeue(prefab.GetComponent<NetworkIdentity>().assetId, out DiveAsteroid waited)
                ? waited
                : Make(prefab, position, rotation, scene);
            rock.transform.SetPositionAndRotation(position, rotation);
            rock.transform.localScale = Vector3.one * size;
            if (waited != null)
                ResetToNew(rock);

            return rock;
        }

        // Server: the rock is gone for everyone.
        public void ServerRemove(DiveAsteroidHealth rock) {
            if (IsReusable(rock.gameObject) == false) {
                NetworkServer.Destroy(rock.gameObject);
                return;
            }

            NetworkServer.UnSpawn(rock.gameObject);
            Give(rock.Asteroid);
        }

        public void Give(DiveAsteroid rock) =>
            PutAway(rock, Time.time + _configuration.RockReuseSeconds);

        // The scene the rocks belong to goes, and they with it.
        public void Clear() =>
            _waiting.Clear();

        // A dangling door has a body of its own in the scene, made for the prop's size.
        public static bool IsReusable(GameObject rock) =>
            rock.TryGetComponent(out DivePropDoor _) == false;

        private bool TryDequeue(uint assetId, out DiveAsteroid rock) {
            rock = null;
            Queue<Waiting> queue = QueueOf(assetId);
            while (queue.TryPeek(out Waiting first)) {
                // They wait in the order they came: the rest came later.
                if (first.Rock != null && Time.time < first.FreeFrom)
                    return false;

                queue.Dequeue();
                rock = first.Rock;
                if (rock != null)
                    return true;
            }

            return false;
        }

        // The network takes a networked object of the scene that is not spawned for one of the scene's own: it gives it a scene id
        // and spawns it. The flag keeps it off those that wait, and no id may be left on one that is taken out.
        private void PutAway(DiveAsteroid rock, float freeFrom) {
            rock.gameObject.SetActive(false);
            rock.gameObject.hideFlags = HideFlags.NotEditable;
            QueueOf(rock.netIdentity.assetId).Enqueue(new Waiting(rock, freeFrom));
        }

        private void ResetToNew(DiveAsteroid rock) {
            rock.gameObject.hideFlags = HideFlags.None;
            rock.netIdentity.sceneId = 0;
            rock.GetComponentsInChildren(true, _parts);
            foreach (IDiveRockPart part in _parts)
                part.ResetToNew();
            _parts.Clear();
        }

        // The prefab's ZenAutoInjecter injects it.
        private static DiveAsteroid Make(DiveAsteroid prefab, Vector3 position, Quaternion rotation, Scene scene) {
            DiveAsteroid rock = Object.Instantiate(prefab, position, rotation);
            // The lobby may still be the active scene on the field's first frame: the rocks belong to the field's scene.
            SceneManager.MoveGameObjectToScene(rock.gameObject, scene);
            return rock;
        }

        private Queue<Waiting> QueueOf(uint assetId) {
            if (_waiting.TryGetValue(assetId, out Queue<Waiting> queue) == false)
                _waiting.Add(assetId, queue = new Queue<Waiting>());

            return queue;
        }
    }
}
