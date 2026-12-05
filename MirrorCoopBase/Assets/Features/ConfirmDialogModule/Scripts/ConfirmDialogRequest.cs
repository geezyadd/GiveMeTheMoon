using System;

namespace Features.ConfirmDialogModule {
    // One question for the confirm dialog: the text, the two buttons' labels and what each answer does.
    public readonly struct ConfirmDialogRequest {
        public const string DEFAULT_YES_LABEL = "Yes";
        public const string DEFAULT_NO_LABEL = "No";

        public string Message { get; }
        public string YesLabel { get; }
        public string NoLabel { get; }
        public Action OnYes { get; }
        public Action OnNo { get; }

        public ConfirmDialogRequest(
            string message,
            Action onYes,
            Action onNo = null,
            string yesLabel = DEFAULT_YES_LABEL,
            string noLabel = DEFAULT_NO_LABEL) {
            Message = message;
            OnYes = onYes;
            OnNo = onNo;
            YesLabel = yesLabel;
            NoLabel = noLabel;
        }
    }
}
