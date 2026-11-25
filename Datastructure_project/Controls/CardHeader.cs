using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Datastructure_project.Controls;

public sealed class CardHeader : UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(CardHeader));

    public static readonly DependencyProperty BadgeProperty =
        DependencyProperty.Register(nameof(Badge), typeof(string), typeof(CardHeader));

    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Badge
    {
        get => (string?)GetValue(BadgeProperty);
        set => SetValue(BadgeProperty, value);
    }

    public CardHeader()
    {
        Margin = new Thickness(0, 0, 0, 16);
        Content = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children =
            {
                new TextBlock
                {
                    FontSize = 19,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center
                },
                new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(226, 241, 239)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(8, 4, 8, 4),
                    Margin = new Thickness(12, 0, 0, 0),
                    Child = new TextBlock
                    {
                        Foreground = new SolidColorBrush(Color.FromRgb(14, 118, 109)),
                        FontSize = 11
                    }
                }
            }
        };
    }
}
