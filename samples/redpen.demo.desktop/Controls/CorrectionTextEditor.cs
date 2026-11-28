using ICSharpCode.AvalonEdit;

namespace redpen.demo.desktop.Controls;

/// <summary>
/// Adapter around the AvalonEdit <see cref="TextEditor"/> exposing MVVM-friendly bindable properties.
/// </summary>
internal sealed class CorrectionTextEditor : TextEditor
{
    public static readonly DependencyProperty BindableTextProperty = DependencyProperty.Register(
        nameof(BindableText),
        typeof(string),
        typeof(CorrectionTextEditor),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBindableTextChanged));

    private bool _isSynchronizing;

    public string BindableText
    {
        get => (string)this.GetValue(BindableTextProperty);
        set => this.SetValue(BindableTextProperty, value);
    }

    public CorrectionTextEditor()
    {
        this.TextChanged += this.OnEditorTextChanged;
    }

    private static void OnBindableTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        CorrectionTextEditor editor = (CorrectionTextEditor)d;
        if (editor._isSynchronizing)
        {
            return;
        }

        string newText = (string?)e.NewValue ?? string.Empty;
        if (editor.Text == newText)
        {
            return;
        }

        editor._isSynchronizing = true;
        try
        {
            editor.Text = newText;
        }
        finally
        {
            editor._isSynchronizing = false;
        }
    }

    private void OnEditorTextChanged(object? sender, EventArgs e)
    {
        if (_isSynchronizing)
        {
            return;
        }

        _isSynchronizing = true;
        try
        {
            this.BindableText = this.Text;
        }
        finally
        {
            _isSynchronizing = false;
        }
    }
}