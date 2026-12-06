using System.Collections.Generic;
using Features.MvpModule;
using Features.SonarModule.Contracts;
using Features.SonarModule.Data;
using Features.SonarModule.Scripts.Configurations;
using Features.SonarModule.Scripts.Core;
using UnityEngine;

namespace Features.SonarModule.Scripts.UI {
    // The sonar window: the scope from the local scope model, the navigator's clicks as console requests. Texts are
    // built only when what they say changes, not every frame. The legend and the hint follow the radar tier in the
    // socket: a rusty sonar lists only the landmarks, a tactical radar adds the threats and says it sweeps by itself.
    public sealed class SonarScopePresenter : PresenterBehaviour<SonarScopeViewBase> {
        private const string STATUS_FORMAT = "{3}    RANGE {0:N0} m    MARKS {1}/{2}    E / ESC: leave";
        private const string NO_SIGNAL_STATUS = "NO SIGNAL: the radar needs repair";
        private const string HINT = "PING (Space): a wave lights up everything around the ship.   CLICK a lit contact: mark it, the crew sees the mark through the haze.";
        private const string LANDMARKS_HINT = "PING (Space): this old sonar finds only stations and contract points.   CLICK a lit contact: mark it for the crew.";
        private const string SWEEP_HINT = "The radar sweeps by itself and remembers what it found; meteors show while they fly.   CLICK a contact: mark it for the crew.";
        private const string ETA_FORMAT = "   ETA {0}:{1:00}";
        private const float SECONDS_PER_MINUTE = 60f;
        private const string RING_LABEL_FORMAT = "{0:N0} m";
        private const string HEADING_FORMAT = "HEADING {0:000}\u00B0";
        private const string STATION_DISTANCE_FORMAT = "STATION {0:0.0} km";
        private const float METERS_PER_KILOMETER = 1000f;
        private const float STATION_DISTANCE_STEP_METERS = 100f;
        private const float FULL_TURN_DEGREES = 360f;

        private readonly SonarScopeModel _sonarScopeModel;
        private readonly SonarConsoleRequests _sonarConsoleRequests;
        private readonly SonarConfiguration _sonarConfiguration;
        private readonly ISonarProfileService _sonarProfileService;
        private readonly List<SonarContactKind> _legendKinds = new();
        private SonarRadarProfile _shownProfile;
        private string _shownRadarName;
        private int _shownEtaSeconds = -2;

        private bool _hasShownStatus;
        private int _shownRangeMeters;
        private int _shownMarkCount;
        private bool _shownIsWorking;
        private int _shownRingRangeMeters = -1;
        private int _shownHeadingDegrees = -1;
        private int _shownStationSteps = -1;

        public SonarScopePresenter(SonarScopeModel sonarScopeModel, SonarConsoleRequests sonarConsoleRequests, SonarConfiguration sonarConfiguration,
                                   ISonarProfileService sonarProfileService) {
            _sonarProfileService = sonarProfileService;
            _sonarScopeModel = sonarScopeModel;
            _sonarConsoleRequests = sonarConsoleRequests;
            _sonarConfiguration = sonarConfiguration;
        }

        protected override void OnViewSet() {
            View.SetRings(_sonarConfiguration.RangeRingCount);
            ShowProfileOnChange();
            View.OnPingClicked += OnPingClicked;
            View.OnCloseClicked += OnCloseClicked;
            View.OnBlipClicked += OnBlipClicked;
            _sonarScopeModel.OnFrameChanged += OnFrameChanged;
            OnFrameChanged();
        }

        protected override void OnDisposed() {
            View.OnPingClicked -= OnPingClicked;
            View.OnCloseClicked -= OnCloseClicked;
            View.OnBlipClicked -= OnBlipClicked;
            _sonarScopeModel.OnFrameChanged -= OnFrameChanged;
        }

        private void OnFrameChanged() {
            SonarScopeFrame frame = _sonarScopeModel.Frame;
            ShowProfileOnChange();
            View.ShowCourse(frame.IsWorking ? frame.CourseShare : 0f);
            View.ShowBlips(_sonarScopeModel.Blips);
            View.ShowWave(frame.WaveShare);
            View.ShowCooldown(frame.CooldownShare);
            View.ShowNoise(frame.IsWorking == false);
            View.ShowNorth(frame.NorthScopePosition);
            bool isStationShown = frame.IsWorking && frame.HasStation;
            View.ShowStationBearing(isStationShown, frame.StationScopePosition);
            ShowStatusOnChange(frame);
            ShowRingLabelsOnChange(frame.RangeMeters);
            ShowHeadingOnChange(frame.HeadingDegrees);
            if (isStationShown)
                ShowStationDistanceOnChange(frame.StationDistanceMeters, frame.EtaSeconds);
        }

        private void ShowProfileOnChange() {
            SonarRadarProfile profile = _sonarProfileService.GetProfile();
            if (profile == _shownProfile)
                return;

            _shownProfile = profile;
            _legendKinds.Clear();
            foreach (SonarContactKind kind in _sonarConfiguration.Kinds) {
                if (profile.Shows(kind))
                    _legendKinds.Add(kind);
            }

            View.ShowLegend(_legendKinds);
            View.ShowHint(profile.IsLandmarksOnly ? LANDMARKS_HINT : profile.IsAutoSweep ? SWEEP_HINT : HINT);
        }

        private void ShowStatusOnChange(SonarScopeFrame frame) {
            int rangeMeters = Mathf.RoundToInt(frame.RangeMeters);
            bool isStatusChanged = _hasShownStatus == false || rangeMeters != _shownRangeMeters || frame.MarkCount != _shownMarkCount || frame.IsWorking != _shownIsWorking
                                   || frame.RadarName != _shownRadarName;
            if (isStatusChanged == false)
                return;

            _hasShownStatus = true;
            _shownRangeMeters = rangeMeters;
            _shownMarkCount = frame.MarkCount;
            _shownIsWorking = frame.IsWorking;
            _shownRadarName = frame.RadarName;
            View.ShowStatus(frame.IsWorking ? string.Format(STATUS_FORMAT, rangeMeters, frame.MarkCount, frame.MarkLimit, frame.RadarName) : NO_SIGNAL_STATUS);
        }

        private void ShowRingLabelsOnChange(float rangeMeters) {
            int roundedRange = Mathf.RoundToInt(rangeMeters);
            if (roundedRange == _shownRingRangeMeters)
                return;

            _shownRingRangeMeters = roundedRange;
            int ringCount = _sonarConfiguration.RangeRingCount;
            for (int i = 0; i < ringCount; i++)
                View.ShowRingLabel(i, string.Format(RING_LABEL_FORMAT, rangeMeters * (i + 1) / ringCount));
        }

        private void ShowHeadingOnChange(float headingDegrees) {
            int roundedHeading = Mathf.RoundToInt(headingDegrees) % Mathf.RoundToInt(FULL_TURN_DEGREES);
            if (roundedHeading == _shownHeadingDegrees)
                return;

            _shownHeadingDegrees = roundedHeading;
            View.ShowHeading(string.Format(HEADING_FORMAT, roundedHeading));
        }

        private void ShowStationDistanceOnChange(float distanceMeters, float etaSeconds) {
            int steps = Mathf.RoundToInt(distanceMeters / STATION_DISTANCE_STEP_METERS);
            int eta = etaSeconds < 0f ? -1 : Mathf.RoundToInt(etaSeconds);
            if (steps == _shownStationSteps && eta == _shownEtaSeconds)
                return;

            _shownStationSteps = steps;
            _shownEtaSeconds = eta;
            string text = string.Format(STATION_DISTANCE_FORMAT, steps * STATION_DISTANCE_STEP_METERS / METERS_PER_KILOMETER);
            if (eta >= 0)
                text += string.Format(ETA_FORMAT, Mathf.FloorToInt(eta / SECONDS_PER_MINUTE), eta % Mathf.RoundToInt(SECONDS_PER_MINUTE));
            View.ShowStationDistance(text);
        }

        private void OnPingClicked() =>
            _sonarConsoleRequests.RequestPing();

        private void OnCloseClicked() =>
            _sonarConsoleRequests.RequestClose();

        private void OnBlipClicked(string contactId) =>
            _sonarConsoleRequests.RequestMark(contactId);
    }
}
