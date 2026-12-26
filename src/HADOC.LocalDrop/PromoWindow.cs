using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HADOC.LocalDrop;

public sealed class PromoWindow : Window
{
    private const string PromoCode = "LDrop-1367";
    private const int Gems = 180;
    private const string ShopUrl = "https://kyzerhadoc.netlify.app/shop.html";

    public PromoWindow()
    {
        Title = "HADOC LocalDrop • Promo Rewards";
        Width = 450;
        Height = 410;
        MinWidth = 430;
        MinHeight = 390;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brush("#080A10");
        Foreground = Brushes.White;
        FontFamily = new FontFamily("Segoe UI");

        var root = new StackPanel { Margin = new Thickness(22) };
        Content = root;

        root.Children.Add(new TextBlock
        {
            Text = "💎  LOCALDROP PROMO",
            FontSize = 21,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 18, 0, 7)
        });
        root.Children.Add(new TextBlock
        {
            Text = "Your app reward is ready to redeem.",
            FontSize = 12,
            Foreground = Brush("#97A4B7"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 17)
        });

        var codeCard = Card();
        var codeContent = (StackPanel)codeCard.Child;
        codeContent.Children.Add(Label("PROMO CODE"));
        codeContent.Children.Add(new TextBlock
        {
            Text = PromoCode,
            FontSize = 26,
            FontWeight = FontWeights.Bold,
            Foreground = Brush("#FF7C87"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 2, 0, 9)
        });
        root.Children.Add(codeCard);

        var rewardCard = Card();
        rewardCard.Margin = new Thickness(0, 0, 0, 14);
        var rewardContent = (StackPanel)rewardCard.Child;
        rewardContent.Children.Add(new TextBlock
        {
            Text = $"+{Gems} GEMS",
            FontSize = 26,
            FontWeight = FontWeights.Bold,
            Foreground = Brush("#4BD49A"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 9, 0, 2)
        });
        rewardContent.Children.Add(new TextBlock
        {
            Text = "HADOC LocalDrop reward",
            FontSize = 10,
            Foreground = Brush("#B8D9C7"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 8)
        });
        root.Children.Add(rewardCard);

        root.Children.Add(new TextBlock
        {
            Text = "Sign in to your KyZer account on the shop page, then redeem this code to claim your Gems.",
            FontSize = 11,
            Foreground = Brush("#97A4B7"),
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(12, 0, 12, 16)
        });

        var buttons = new Grid();
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        buttons.ColumnDefinitions.Add(new ColumnDefinition());

        var copy = ActionButton("Copy Code", Brush("#202B3C"));
        copy.Margin = new Thickness(0, 0, 5, 0);
        copy.Click += (_, _) =>
        {
            try
            {
                Clipboard.SetText(PromoCode);
                copy.Content = "✓ Code Copied";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Copy failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };

        var redeem = ActionButton("Redeem Gems ↗", Brush("#F0525D"));
        redeem.Margin = new Thickness(5, 0, 0, 0);
        redeem.Click += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(ShopUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not open shop",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };

        Grid.SetColumn(redeem, 1);
        buttons.Children.Add(copy);
        buttons.Children.Add(redeem);
        root.Children.Add(buttons);
    }

    private static Border Card() => new()
    {
        Background = Brush("#121722"),
        BorderBrush = Brush("#2A3548"),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(13),
        Padding = new Thickness(14),
        Margin = new Thickness(0, 0, 0, 12),
        Child = new StackPanel()
    };

    private static TextBlock Label(string value) => new()
    {
        Text = value,
        FontSize = 10,
        FontWeight = FontWeights.SemiBold,
        Foreground = Brush("#97A4B7"),
        HorizontalAlignment = HorizontalAlignment.Center
    };

    private static Button ActionButton(string text, Brush background) => new()
    {
        Content = text,
        Background = background,
        Foreground = Brushes.White,
        BorderBrush = background,
        BorderThickness = new Thickness(0),
        Padding = new Thickness(12, 11, 12, 11),
        FontSize = 12,
        FontWeight = FontWeights.SemiBold,
        Cursor = System.Windows.Input.Cursors.Hand
    };

    private static SolidColorBrush Brush(string color) =>
        new((Color)ColorConverter.ConvertFromString(color));
}
