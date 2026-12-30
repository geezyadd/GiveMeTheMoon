using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Features.SavingSystemModule.Contracts;
using Newtonsoft.Json;

namespace Features.RunSaveModule.Editor.Tests {
    // Saves as the real service keeps them in memory: as JSON, with no disk.
    public sealed class MemorySaves : ISaveService {
        private readonly Dictionary<string, (string File, string Json)> _data = new();

        public void LoadFiles() { }
        public UniTask LoadFilesAsync() => UniTask.CompletedTask;
        public void Save(string id, object data, string fileName) => _data[id] = (fileName, JsonConvert.SerializeObject(data));
        public void SaveRange(IReadOnlyDictionary<string, object> dataById, string fileName) => throw new NotSupportedException();
        public void Commit(string fileName) { }
        public UniTask CommitAsync(string fileName) => UniTask.CompletedTask;
        public bool Contains(string id) => _data.ContainsKey(id);
        public T Load<T>(string id) => TryLoad(id, out T data) ? data : default;

        public bool TryLoad<T>(string id, out T data) {
            bool isThere = _data.TryGetValue(id, out (string File, string Json) saved);
            data = isThere ? JsonConvert.DeserializeObject<T>(saved.Json) : default;
            return isThere;
        }

        public void LoadInto(string id, object target) => throw new NotSupportedException();
        public Dictionary<string, T> LoadRange<T>(IEnumerable<string> ids) => throw new NotSupportedException();
        public void Delete(string id) => _data.Remove(id);
        public void DeleteRange(IEnumerable<string> ids) => throw new NotSupportedException();

        public void DeleteFile(string fileName) {
            foreach (string id in _data.Where(entry => entry.Value.File == fileName).Select(entry => entry.Key).ToArray())
                _data.Remove(id);
        }
    }
}
