namespace redpen.demo.desktop.Converters;

internal sealed class TextEditorStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not ETextEditorStatus status)
        {
            return string.Empty;
        }

        return status switch
        {
            ETextEditorStatus.Ready => Strings.TextEditor_StatusReady,
            ETextEditorStatus.Correcting => Strings.TextEditor_StatusCorrecting,
            ETextEditorStatus.Canceled => Strings.TextEditor_StatusCanceled,
            ETextEditorStatus.Failed => Strings.TextEditor_StatusFailed,
            _ => string.Empty,
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
