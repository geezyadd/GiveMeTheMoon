using System;
using Features.MvpModule;

namespace Features.MenuModule.Scripts.RunSlots {
    public abstract class RunSlotsViewBase : ViewBehaviour {
        public Action<int> OnContinueClicked;
        public Action<int> OnNewClicked;
        public Action OnBackClicked;

        public abstract int SlotCount { get; }
        public abstract void Show(int slot, RunSlotRow row);
    }
}
