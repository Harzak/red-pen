using System.Windows.Input;

namespace redpen.demo.desktop.Controls;

internal sealed class CancellableButton : Button
{
    public static readonly DependencyProperty RunCommandProperty = DependencyProperty.Register(
        nameof(RunCommand), typeof(ICommand), typeof(CancellableButton), new PropertyMetadata(null, OnStateChanged));

    public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(
        nameof(CancelCommand), typeof(ICommand), typeof(CancellableButton), new PropertyMetadata(null, OnStateChanged));

    public static readonly DependencyProperty IsRunningProperty = DependencyProperty.Register(
        nameof(IsRunning), typeof(bool), typeof(CancellableButton), new PropertyMetadata(false, OnStateChanged));

    public static readonly DependencyProperty RunContentProperty = DependencyProperty.Register(
        nameof(RunContent), typeof(object), typeof(CancellableButton), new PropertyMetadata(null, OnStateChanged));

    public static readonly DependencyProperty CancelContentProperty = DependencyProperty.Register(
        nameof(CancelContent), typeof(object), typeof(CancellableButton), new PropertyMetadata(null, OnStateChanged));

    static CancellableButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CancellableButton), new FrameworkPropertyMetadata(typeof(Button)));
    }

    public CancellableButton()
    {
        this.SetResourceReference(StyleProperty, typeof(Button));
    }

    public ICommand? RunCommand
    {
        get => (ICommand?)this.GetValue(RunCommandProperty);
        set => this.SetValue(RunCommandProperty, value);
    }

    public ICommand? CancelCommand
    {
        get => (ICommand?)this.GetValue(CancelCommandProperty);
        set => this.SetValue(CancelCommandProperty, value);
    }

    public bool IsRunning
    {
        get => (bool)this.GetValue(IsRunningProperty);
        set => this.SetValue(IsRunningProperty, value);
    }

    public object? RunContent
    {
        get => this.GetValue(RunContentProperty);
        set => this.SetValue(RunContentProperty, value);
    }

    public object? CancelContent
    {
        get => this.GetValue(CancelContentProperty);
        set => this.SetValue(CancelContentProperty, value);
    }

    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((CancellableButton)d).UpdateState();
    }

    private void UpdateState()
    {
        if (this.IsRunning)
        {
            this.Content = this.CancelContent;
            this.Command = this.CancelCommand;
        }
        else
        {
            this.Content = this.RunContent;
            this.Command = this.RunCommand;
        }
    }
}
