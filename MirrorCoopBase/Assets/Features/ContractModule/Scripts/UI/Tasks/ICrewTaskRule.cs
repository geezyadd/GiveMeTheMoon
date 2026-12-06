using System.Collections.Generic;

namespace Features.ContractModule.Scripts.UI.Tasks {
    public interface ICrewTaskRule {
        // Fills the task lines for the state, the urgent ones first.
        public void Collect(CrewTaskState state, List<CrewTask> results);
    }
}
