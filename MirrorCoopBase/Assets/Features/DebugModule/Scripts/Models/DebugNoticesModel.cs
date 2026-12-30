using System;
using Features.DebugModule.Contracts;

namespace Features.DebugModule.Scripts.Models {
    public sealed class DebugNoticesModel : IDebugNotices {
        public event Action<string> OnShown;

        public void Show(string text) =>
            OnShown?.Invoke(text);
    }
}
