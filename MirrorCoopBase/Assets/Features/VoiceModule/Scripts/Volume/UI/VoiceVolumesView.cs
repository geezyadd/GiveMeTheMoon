using Features.MvpModule;
using UnityEngine;

namespace Features.VoiceModule.Volume.UI {
    public abstract class VoiceVolumesViewBase : ViewBehaviour {
        public abstract VoiceVolumeRow CreateRow();
        public abstract void DestroyRow(VoiceVolumeRow row);
    }

    // The pause menu's voice volumes: a row per other player, made from the row prefab inside the container.
    public sealed class VoiceVolumesView : VoiceVolumesViewBase {
        [SerializeField] private Transform _rowsContainer;
        [SerializeField] private VoiceVolumeRow _rowPrefab;

        public override VoiceVolumeRow CreateRow() =>
            Instantiate(_rowPrefab, _rowsContainer);

        public override void DestroyRow(VoiceVolumeRow row) =>
            Destroy(row.gameObject);
    }
}
