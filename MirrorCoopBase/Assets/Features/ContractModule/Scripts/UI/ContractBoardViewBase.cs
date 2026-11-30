using System;
using System.Collections.Generic;
using Features.MvpModule;

namespace Features.ContractModule.Scripts.UI {
    public abstract class ContractBoardViewBase : ViewBehaviour {
        public event Action<int> OnTakeClicked;
        public event Action OnDeclineClicked;
        public event Action OnCloseClicked;

        public abstract void SetOffers(IReadOnlyList<ContractOfferDisplay> offers);
        public abstract void SetActiveContract(ContractActiveDisplay active);

        protected void InvokeTakeClicked(int index) =>
            OnTakeClicked?.Invoke(index);

        protected void InvokeDeclineClicked() =>
            OnDeclineClicked?.Invoke();

        protected void InvokeCloseClicked() =>
            OnCloseClicked?.Invoke();
    }
}
