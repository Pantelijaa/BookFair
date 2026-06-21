namespace CommunityHub.Ui.Services.Interfaces
{
    /// <summary>
    /// Encapsulates showing a confirm/cancel popup dialog before significant,
    /// hard-to-undo actions (registering a building, rejecting a request, logging out, etc.).
    /// </summary>
    public interface IPopupService
    {
        /// <summary>
        /// Shows a modal confirm/cancel dialog styled like the rest of the app.
        /// </summary>
        /// <param name="message">
        /// The already-localized message to display (callers resolve the text via
        /// <c>ITranslationService</c> using a resx key, e.g. <c>_translationService["ConfirmRegisterBuildingMessage"]</c>).
        /// </param>
        /// <param name="title">
        /// Optional localized title. If omitted, a generic localized "Confirm action" title is used.
        /// </param>
        /// <returns><c>true</c> if the user confirmed, <c>false</c> if they cancelled or closed the dialog.</returns>
        bool Confirm(string message, string? title = null);
    }
}
