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

    [ObservableProperty]
    private string _text = string.Empty;

    [ObservableProperty]
    private string _correctedText = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public TextEditorViewModel(ITextCorrectionService correctionService, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(correctionService);
        ArgumentNullException.ThrowIfNull(localizer);

        _correctionService = correctionService;

        this.AvailableCorrectionModes = LocalizedEnumOption<ETextCorrectionMode>.CreateAll(localizer);
        this.AvailableResponseModes = LocalizedEnumOption<ETextResponseMode>.CreateAll(localizer);
        this.AvailableLanguagesModes = LocalizedEnumOption<ETextLanguages>.CreateAll(localizer);
        this.SelectedCorrectionMode = ETextCorrectionMode.GrammarAndSpelling;
        this.SelectedResponseMode = ETextResponseMode.Concise;
        this.SelectedLanguage = ETextLanguages.English;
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
        };
        TextCorrectionResult result = await _correctionService.CorrectAsync(this.Text, options, cancellationToken).ConfigureAwait(false);

        this.CorrectedText = result.IsSuccess ? result.CorrectedText : string.Empty;
        this.ErrorMessage = result.IsSuccess ? string.Empty : result.ErrorMessage;
    }
}