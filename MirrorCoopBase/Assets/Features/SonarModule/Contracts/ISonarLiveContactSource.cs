using System.Collections.Generic;
using UnityEngine;

namespace Features.SonarModule.Contracts {
    // Fast movers (meteors): read every frame while a radar that shows threats is open, drawn where they are now rather
    // than where a ping found them. Their kinds are moving threats and are never marked.
    public interface ISonarLiveContactSource {
        // Adds the contacts within the radius of the center; the list is the caller's and is not cleared.
        public void CollectLiveContacts(Vector3 center, float radius, List<SonarContact> results);
    }
}
