using System.Collections.Generic;
using Features.MvpModule;

namespace Features.ContractModule.Scripts.UI.Tasks {
    public abstract class CrewTaskBarViewBase : ViewBehaviour {
        // The task lines top to bottom; none hides the bar.
        public abstract void SetTasks(IReadOnlyList<CrewTask> tasks);
    }
}
