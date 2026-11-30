using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Scripts.Course;

namespace Features.ConstellationSearchModule.Scripts.Training {
    // The lobby's course: all the catalog's constellations, each once, in a new order every start.
    public sealed class ConstellationTrainingService : IConstellationTrainingService {
        private readonly IConstellationCourseService _constellationCourseService;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly IConstellationTrainingOrder _constellationTrainingOrder;
        private readonly List<int> _order = new();
        private readonly List<string> _constellationIds = new();

        public bool IsRunning => _constellationCourseService.IsRunning;

        public ConstellationTrainingService(IConstellationCourseService constellationCourseService, ConstellationCatalog constellationCatalog,
                                            IConstellationTrainingOrder constellationTrainingOrder) {
            _constellationCourseService = constellationCourseService;
            _constellationCatalog = constellationCatalog;
            _constellationTrainingOrder = constellationTrainingOrder;
        }

        public void ServerStart() {
            if (IsRunning)
                return;

            _constellationTrainingOrder.Fill(_order, _constellationCatalog.Constellations.Count);
            _constellationIds.Clear();
            foreach (int index in _order)
                _constellationIds.Add(_constellationCatalog.Constellations[index].Id);

            _constellationCourseService.ServerStart(_constellationIds);
        }

        public void ServerStop() =>
            _constellationCourseService.ServerStop();

        public void ServerToggle() {
            if (IsRunning)
                ServerStop();
            else
                ServerStart();
        }
    }
}
