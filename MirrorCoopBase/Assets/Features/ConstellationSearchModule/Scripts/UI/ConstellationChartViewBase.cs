using System;
using Features.ConstellationModule.Scripts.Core;
using Features.MvpModule;

namespace Features.ConstellationSearchModule.Scripts.UI {
    public abstract class ConstellationChartViewBase : ViewBehaviour {
        // The chart is off the screen: its textures are no longer drawn.
        public abstract event Action OnFadedOut;

        // Lays the chart over the screen's centre at its angular size, with the constellation's name under it, and fades
        // it in over these seconds (0: at once) from how visible the chart is now.
        public abstract void ShowChart(ConstellationChart chart, string constellationName, float fadeSeconds);
        // Fades the chart off the screen over these seconds (0: at once), then raises OnFadedOut (at once with no chart).
        public abstract void FadeOutChart(float fadeSeconds);
        // The camera's tangent of half its vertical view angle now, so the chart keeps the sky's scale.
        public abstract void FitChart(float halfViewTangent);
    }
}
