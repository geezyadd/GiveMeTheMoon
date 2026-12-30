using System;
using Cysharp.Threading.Tasks;
using Features.SavingSystemModule.Contracts;
using UnityEngine;

namespace Features.RunSaveModule.Data {
    // The save slots on this computer, a file each.
    public sealed class RunSaveSlots {
        private readonly ISaveService _saves;

        public RunSaveSlots(ISaveService saves) =>
            _saves = saves;

        // The last write is still on its way to the disk.
        public bool IsWriting { get; private set; }

        public bool TryGetSummary(int slot, out RunSaveSummary summary) =>
            _saves.TryLoad(SummaryId(slot), out summary) && summary != null;

        public bool TryLoad(int slot, out RunSaveData data) =>
            _saves.TryLoad(FileName(slot), out data) && data != null;

        // Over what the slot held.
        public void Write(int slot, RunSaveData data, RunSaveSummary summary) {
            string fileName = FileName(slot);
            _saves.Save(fileName, data, fileName);
            _saves.Save(SummaryId(slot), summary, fileName);
            CommitAsync(fileName).Forget();
        }

        private async UniTaskVoid CommitAsync(string fileName) {
            IsWriting = true;
            try {
                await _saves.CommitAsync(fileName);
            }
            catch (Exception exception) {
                Debug.LogException(exception);
            }
            finally {
                IsWriting = false;
            }
        }

        private static string FileName(int slot) => $"run_slot{slot + 1}";
        private static string SummaryId(int slot) => FileName(slot) + "_summary";
    }
}
