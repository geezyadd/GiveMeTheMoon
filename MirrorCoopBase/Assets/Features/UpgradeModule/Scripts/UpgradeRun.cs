using UnityEngine;
using Zenject;

namespace Features.UpgradeModule {
    // Stands in the scene of a run: while it is there the players' upgrades count, and every run starts with none bought.
    public sealed class UpgradeRun : MonoBehaviour {
        private UpgradeRunModel _run;

        [Inject]
        private void InjectDependencies(UpgradeRunModel run) {
            _run = run;
            _run.Begin();
        }

        private void OnDestroy() =>
            _run?.End();
    }
}
