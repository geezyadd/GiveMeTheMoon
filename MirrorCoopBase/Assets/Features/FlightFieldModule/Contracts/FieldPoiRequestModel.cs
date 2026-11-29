using System.Collections.Generic;

namespace Features.FlightFieldModule.Contracts {
    // Server: the points of interest the next field must place (the active contract writes them) and whether they form
    // a chain; the field request of a launch takes a copy. Empty: a field without points of interest.
    public sealed class FieldPoiRequestModel {
        private readonly List<FieldPoiRequest> _requests = new();

        public IReadOnlyList<FieldPoiRequest> Requests => _requests;
        public FieldPoiChain Chain { get; private set; } = FieldPoiChain.None;

        public void SetRequests(IReadOnlyList<FieldPoiRequest> requests, FieldPoiChain chain) {
            _requests.Clear();
            for (int i = 0; i < requests.Count; i++)
                _requests.Add(requests[i]);

            Chain = chain ?? FieldPoiChain.None;
        }

        public void Clear() {
            _requests.Clear();
            Chain = FieldPoiChain.None;
        }
    }
}
