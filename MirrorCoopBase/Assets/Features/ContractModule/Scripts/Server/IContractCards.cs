using System;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: the cards laid out on the active contract's regular points.
    public interface IContractCards {
        // The card of the point at this index and how to lay it out again (null once its place is gone).
        public void ServerAdd(int pointIndex, GameObject card, Func<GameObject> layOutAgain);
        public void ServerClear();
    }
}
