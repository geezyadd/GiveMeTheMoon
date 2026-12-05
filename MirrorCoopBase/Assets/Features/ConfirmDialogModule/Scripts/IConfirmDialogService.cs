namespace Features.ConfirmDialogModule {
    // "Are you sure?" for any action: Show opens the dialog with the request's text, Yes runs OnYes, No (or Esc)
    // runs OnNo; the dialog closes before either runs. A new request while one is open answers the old one with No.
    // The caller owns the cursor: in gameplay free it before Show (the pause menu and the main menu already do).
    public interface IConfirmDialogService {
        bool IsOpen { get; }
        ConfirmDialogRequest Current { get; }

        void Show(ConfirmDialogRequest request);
        void Answer(bool isYes);
    }
}
