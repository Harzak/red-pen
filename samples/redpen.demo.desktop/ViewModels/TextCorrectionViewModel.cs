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
    private string _selectedModel = string.Empty;

    [ObservableProperty]
    private string _text = string.Empty;

    [ObservableProperty]
    private string _correctedText = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public TextEditorViewModel(ITextCorrectionService correctionService, ILocalizer localizer, IOptions<ChatClientSettings> clientOptions)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(clientOptions);

        _correctionService = correctionService ?? throw new ArgumentNullException(nameof(correctionService));

        this.AvailableCorrectionModes = LocalizedEnumOption<ETextCorrectionMode>.CreateAll(localizer);
        this.SelectedCorrectionMode = ETextCorrectionMode.GrammarAndSpelling;

        this.AvailableResponseModes = LocalizedEnumOption<ETextResponseMode>.CreateAll(localizer);
        this.SelectedResponseMode = ETextResponseMode.Concise;

        this.AvailableLanguagesModes = LocalizedEnumOption<ETextLanguages>.CreateAll(localizer);
        this.SelectedLanguage = ETextLanguages.English;

        this.AvailableModels = clientOptions.Value.Models.Select(x => x.Name).ToList();
        this.SelectedModel = this.AvailableModels.Count > 0 ? this.AvailableModels[0] : string.Empty;
    }

    [RelayCommand]
    private async Task CorrectAsync(CancellationToken cancellationToken)
    {
        this.ErrorMessage = string.Empty;

        TextCorrectionOptions options = new()
        {
            TextLanguage = CultureInfo.CurrentUICulture,
            CorrectionMode = this.SelectedCorrectionMode,
            ResponseMode = this.SelectedResponseMode,
            Model = this.SelectedModel,
        };
        TextCorrectionResult result = await _correctionService.CorrectAsync(this.Text, options, cancellationToken).ConfigureAwait(false);

        this.CorrectedText = result.IsSuccess ? result.CorrectedText : string.Empty;
        this.ErrorMessage = result.IsSuccess ? string.Empty : result.ErrorMessage;
    }
}