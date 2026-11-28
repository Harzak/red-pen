namespace redpen.demo.desktop.ViewModels;

internal sealed partial class TextEditorViewModel : ViewModelBase
{
    private readonly ITextCorrectionService _correctionService;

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

    public TextEditorViewModel(ITextCorrectionService correctionService, ILocalizer localizer, IOptions<ChatClientSettings> clientOptions)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(clientOptions);

        _correctionService = correctionService ?? throw new ArgumentNullException(nameof(correctionService));

        this.AvailableCorrectionModes = LocalizedEnumOption<ETextCorrectionMode>.CreateAll(localizer);
        this.AvailableResponseModes = LocalizedEnumOption<ETextResponseMode>.CreateAll(localizer);
        this.AvailableLanguagesModes = LocalizedEnumOption<ETextLanguages>.CreateAll(localizer);
        this.AvailableModels = clientOptions.Value.Models.Select(x => x.Name).ToList();

        this.SelectedCorrectionMode = ETextCorrectionMode.GrammarAndSpelling;
        this.SelectedResponseMode = ETextResponseMode.Concise;
        this.SelectedLanguage = ETextLanguages.English;
        this.SelectedModel = this.AvailableModels.Count > 0 ? this.AvailableModels[0] : string.Empty;
        this.SelectedModel = string.Empty;
        this.Text = string.Empty;
        this.CorrectedText = string.Empty;
        this.Duration = TimeSpan.Zero;
        this.TokenUsage = 0;
    }

    [RelayCommand]
    private async Task CorrectAsync(CancellationToken cancellationToken)
    {
        TextCorrectionOptions options = new()
        {
            TextLanguage = CultureInfo.CurrentUICulture,
            CorrectionMode = this.SelectedCorrectionMode,
            ResponseMode = this.SelectedResponseMode,
            Model = this.SelectedModel,
        };
        TextCorrectionResult result = await _correctionService.CorrectAsync(this.Text, options, cancellationToken).ConfigureAwait(false);

        this.CorrectedText = result.IsSuccess ? result.CorrectedText : result.ErrorMessage;
        this.TokenUsage = result.TotalTokenUsage;
        this.Duration = result.TotalDuration;
    }
}