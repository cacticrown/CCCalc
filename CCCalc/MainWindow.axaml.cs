using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;

namespace CCCalc;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Opened += (_, _) => ExpressionBox.Focus();
        
        string[] adjectives =
        {
            "amazing", "wonderful", "fantastic", "incredible", "brilliant",
            "magnificent", "spectacular", "marvelous", "excellent", "outstanding",
            "phenomenal", "extraordinary", "remarkable", "splendid", "superb",
            "glorious", "fabulous", "astonishing", "impressive", "delightful",
            "legendary", "majestic", "beautiful", "charming", "stunning",
            "terrific", "radical", "epic", "unbelievable", "mind-blowing",
            "breathtaking", "delicious", "wholesome", "unparalleled", "triumphant",
            "magnanimous", "unstoppable", "stupendous", "preposterous", "godlike"
        };

        string adjective = adjectives[Random.Shared.Next(adjectives.Length)];

        Title = $"cacticrown's {adjective} calculator";
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        string action = button.Tag.ToString();

        switch (action)
        {
            case "CLEAR":
                ExpressionBox.Text = "";
                break;

            case "BACKSPACE":
                Backspace();
                break;

            case "EQUALS":
                Calculate();
                break;

            default:
                Insert(action);
                break;
        }

        ExpressionBox.Focus();
    }

    private void Insert(string value)
    {
        string text = ExpressionBox.Text ?? string.Empty;

        ExpressionBox.Text = text.Remove(ExpressionBox.SelectionStart, ExpressionBox.SelectionEnd - ExpressionBox.SelectionStart).Insert(ExpressionBox.SelectionStart, value);
        ExpressionBox.CaretIndex = ExpressionBox.SelectionStart + value.Length;
    }

    private void Backspace()
    {
        string text = ExpressionBox.Text ?? string.Empty;

        if (ExpressionBox.SelectionStart == ExpressionBox.SelectionEnd && ExpressionBox.SelectionStart > 0)
        {
            ExpressionBox.SelectionStart--;
        }

        if (ExpressionBox.SelectionStart == ExpressionBox.SelectionEnd)
        {
            return;
        }

        ExpressionBox.Text = text.Remove(ExpressionBox.SelectionStart, ExpressionBox.SelectionEnd - ExpressionBox.SelectionStart);
        ExpressionBox.CaretIndex = ExpressionBox.SelectionStart;
    }
    
    private void OnExpressionKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Calculate();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            ExpressionBox.Text = "";
            e.Handled = true;
        }
    }
    
    private void OnExpressionTextChanged(object? sender, TextChangedEventArgs e)
    {
        string expression = ExpressionBox.Text;

        if (string.IsNullOrWhiteSpace(expression))
        {
            ResultText.Text = "";
            return;
        }

        if (ExpressionEvaluator.TryEvaluate(expression, out double result))
        {
            ResultText.Text = result.ToString();
        }
        else
        {
            ResultText.Text = "Invalid expression";
        }
    }

    private void Calculate()
    {
        string expression = ExpressionBox.Text;

        if (!ExpressionEvaluator.TryEvaluate(expression, out double result))
        {
            ResultText.Text = "Invalid expression";
            return;
        }

        ExpressionBox.Text = result.ToString();
        ExpressionBox.CaretIndex = ExpressionBox.Text.Length;
    }
}