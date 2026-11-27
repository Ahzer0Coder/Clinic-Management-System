using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Data;

namespace Datastructure_project.Controls;

public sealed class StatCard : Border
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(StatCard));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(StatCard));

    public static readonly DependencyProperty ValueBrushProperty =
        DependencyProperty.Register(nameof(ValueBrush), typeof(Brush), typeof(StatCard), new PropertyMetadata(Brushes.Black));

    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public Brush? ValueBrush
    {
        get => (Brush?)GetValue(ValueBrushProperty);
        set => SetValue(ValueBrushProperty, value);
    }

    public StatCard()
    {
        Background = Brushes.White;
        BorderBrush = new SolidColorBrush(Color.FromRgb(220, 231, 230));
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(15);
        Padding = new Thickness(16);

        var label = new TextBlock { FontSize = 13, Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139)) };
        label.SetBinding(TextBlock.TextProperty, new Binding(nameof(Label)) { Source = this });
        var value = new TextBlock { FontSize = 28, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 5, 0, 0) };
        value.SetBinding(TextBlock.TextProperty, new Binding(nameof(Value)) { Source = this });
        value.SetBinding(TextBlock.ForegroundProperty, new Binding(nameof(ValueBrush)) { Source = this, FallbackValue = Brushes.Black });
        Child = new StackPanel { Children = { label, value } };
    }
}
