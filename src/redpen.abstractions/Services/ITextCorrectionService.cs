namespace redpen.abstractions.Services;

public interface ITextCorrectionService
{
    /// <summary>
    /// Asynchronously corrects the specified text using the provided correction options.
    /// </summary>
    /// <remarks>Cancellation is observed through <paramref name="cancellationToken"/>.</remarks>
    /// <param name="text">Text to correct.</param>
    /// <param name="options">Options that control how correction is performed.</param>
    /// <param name="cancellationToken">Token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the correction outcome.</returns>
    Task<TextCorrectionResult> CorrectAsync(string text, TextCorrectionOptions options,CancellationToken cancellationToken = default);
}
