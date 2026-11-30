using System.Collections.Generic;

namespace Features.FlightFieldModule.Contracts {
    // Server: told when a field with the requested points of interest is published (every request placed, in request
    // order) and when that field is taken down at the end of the flight.
    public interface IFieldPoiListener {
        public void ServerOnPointsPlaced(IReadOnlyList<FieldPoiPlaced> points);
        public void ServerOnFieldCleared();
    }
}
