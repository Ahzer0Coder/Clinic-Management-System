using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Datastructure_project.Controls;

public class StatCard : Border
{
    private TextBlock labelText = new TextBlock();
    private TextBlock valueText = new TextBlock();

    public string Label
    {
        get { return labelText.Text; }
        set { labelText.Text = value; }
    }

    public string Value
    {
        get { return valueText.Text; }
        set { valueText.Text = value; }
    }

    public Brush ValueBrush
    {
        get { return valueText.Foreground; }
        set { valueText.Foreground = value; }
    }

    public StatCard()
    {
        Background = Brushes.White;
        BorderBrush = Brushes.LightGray;
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(15);
        Padding = new Thickness(16);

        labelText.FontSize = 13;
        labelText.Foreground = Brushes.Gray;

        valueText.FontSize = 28;
        valueText.FontWeight = FontWeights.Bold;
        valueText.Margin = new Thickness(0, 5, 0, 0);

        StackPanel panel = new StackPanel();
        panel.Children.Add(labelText);
        panel.Children.Add(valueText);
        Child = panel;
    }
}
