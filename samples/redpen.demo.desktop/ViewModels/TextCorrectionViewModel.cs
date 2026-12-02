namespace redpen.demo.desktop.ViewModels;

internal sealed partial class TextEditorViewModel : ViewModelBase
{
    private readonly ITextCorrectionService _correctionService;
    private readonly IChatHostHealthService _healthService;

    #region Bindings
    public IReadOnlyList<LocalizedEnumOption<ETextCorrectionMode>> AvailableCorrectionModes { get; }

    public IReadOnlyList<LocalizedEnumOption<ETextResponseMode>> AvailableResponseModes { get; }

    public IReadOnlyList<LocalizedEnumOption<ETextLanguages>> AvailableLanguagesModes { get; }

    [ObservableProperty]
    private ETextCorrectionMode _selectedCorrectionMode;

    [ObservableProperty]
    private ETextResponseMode _selectedResponseMode;

    [ObservableProperty]
    private ETextLanguages _selectedLanguage;

    public IReadOnlyList<string> AvailableModels { get; }

    [ObservableProperty]
    private string _selectedModel;

    [ObservableProperty]
    private string _text;

    [ObservableProperty]
    private string _correctedText;

    [ObservableProperty]
    private TimeSpan _duration;

    [ObservableProperty]
    private long _tokenUsage;

    [ObservableProperty]
    private ETextEditorStatus _status;
    #endregion

    public TextEditorViewModel(
        ITextCorrectionService correctionService,
        IChatHostHealthService healthService,
        ILocalizer localizer,
        IOptions<ChatClientSettings> clientOptions)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(clientOptions);

        _correctionService = correctionService ?? throw new ArgumentNullException(nameof(correctionService));
        _healthService = healthService ?? throw new ArgumentNullException(nameof(healthService));

        this.AvailableCorrectionModes = LocalizedEnumOption<ETextCorrectionMode>.CreateAll(localizer);
        this.AvailableResponseModes = LocalizedEnumOption<ETextResponseMode>.CreateAll(localizer);
        this.AvailableLanguagesModes = LocalizedEnumOption<ETextLanguages>.CreateAll(localizer);
        this.AvailableModels = clientOptions.Value.Models.Select(x => x.Name).ToList();

        this.SelectedCorrectionMode = ETextCorrectionMode.GrammarAndSpelling;
        this.SelectedResponseMode = ETextResponseMode.Concise;
        this.SelectedLanguage = ETextLanguages.English;
        this.SelectedModel = this.AvailableModels.Count > 0 ? this.AvailableModels[0] : string.Empty;
        this.Text = string.Empty;
        this.CorrectedText = string.Empty;
        this.Duration = TimeSpan.Zero;
        this.TokenUsage = 0;
        this.Status = ETextEditorStatus.Ready;
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task CheckHostAsync(CancellationToken cancellationToken) // no button, use initialize to check host health on viewmodel initialization
    {
        this.Status = ETextEditorStatus.Correcting;

        try
        {
            OperationResult result = await _healthService.CheckAsync(this.SelectedModel, cancellationToken).ConfigureAwait(false);

            this.Status = result.IsSuccess ? ETextEditorStatus.Ready : ETextEditorStatus.Failed;
            if (result.IsFailed)
            {
                this.CorrectedText = result.ErrorMessage;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            this.Status = ETextEditorStatus.Canceled;
        }
        catch (InvalidOperationException exception)
        {
            this.CorrectedText = exception.Message;
            this.Status = ETextEditorStatus.Failed;
        }
        catch (NotSupportedException exception)
        {
            this.CorrectedText = exception.Message;
            this.Status = ETextEditorStatus.Failed;
        }
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task CorrectAsync(CancellationToken cancellationToken)
    {
        TextCorrectionOptions options = new()
        {
            TextLanguage = CultureInfo.CurrentUICulture,
            CorrectionMode = this.SelectedCorrectionMode,
            ResponseMode = this.SelectedResponseMode,
            Model = this.SelectedModel,
        };

        this.Status = ETextEditorStatus.Correcting;
        this.TokenUsage = 0;

        TextCorrectionResult result;
        try
        {
            OperationResult healthResult = await _healthService.CheckAsync(this.SelectedModel, cancellationToken).ConfigureAwait(false);
            if (healthResult.IsFailed)
            {
                this.CorrectedText = healthResult.ErrorMessage;
                this.Duration = TimeSpan.Zero;
                this.Status = ETextEditorStatus.Failed;
                return;
            }

            result = await _correctionService.CorrectAsync(this.Text, options, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            this.CorrectedText = string.Empty;
            this.Duration = TimeSpan.Zero;
            this.Status = ETextEditorStatus.Canceled;
            return;
        }
        catch (InvalidOperationException exception)
        {
            this.CorrectedText = exception.Message;
            this.Duration = TimeSpan.Zero;
            this.Status = ETextEditorStatus.Failed;
            return;
        }
        catch (NotSupportedException exception)
        {
            this.CorrectedText = exception.Message;
            this.Duration = TimeSpan.Zero;
            this.Status = ETextEditorStatus.Failed;
            return;
        }

        this.CorrectedText = result.IsSuccess ? result.CorrectedText : result.ErrorMessage;
        this.TokenUsage = result.TotalTokenUsage;
        this.Duration = result.TotalDuration;
        this.Status = result.IsSuccess ? ETextEditorStatus.Ready : ETextEditorStatus.Failed;
    }
}