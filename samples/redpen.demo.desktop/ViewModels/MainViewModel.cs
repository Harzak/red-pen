namespace redpen.demo.desktop.ViewModels;

internal sealed class MainViewModel : ViewModelBase
{
    public TextEditorViewModel TextEditor { get; }

    public MainViewModel(TextEditorViewModel textEditor)
    {
        ArgumentNullException.ThrowIfNull(textEditor);

        this.TextEditor = textEditor;
    }
}