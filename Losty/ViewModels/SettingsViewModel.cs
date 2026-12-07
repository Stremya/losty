using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; }

    [ObservableProperty]
    public partial bool IsRulesExpanded { get; set; }

    [ObservableProperty]
    public partial string SupportEmail { get; set; } = "support@losty-edu.ru";

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    public SettingsViewModel()
    {
        IsDarkTheme = Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        ApplyThemeVariant(value);
    }

    [RelayCommand]
    private void SetLightTheme()
    {
        IsDarkTheme = false;
        ApplyThemeVariant(false);
        StatusMessage = "Выбрана светлая тема.";
    }

    [RelayCommand]
    private void SetDarkTheme()
    {
        IsDarkTheme = true;
        ApplyThemeVariant(true);
        StatusMessage = "Выбрана тёмная тема.";
    }

    [RelayCommand]
    private void ToggleRules()
    {
        IsRulesExpanded = !IsRulesExpanded;
    }

    [RelayCommand]
    private void OpenTelegram()
    {
        StatusMessage = "Переход в Telegram-поддержку @losty_support (мок).";
    }

    [RelayCommand]
    private async Task CopySupportEmailAsync(Control? sourceControl)
    {
        var topLevel = TopLevel.GetTopLevel(sourceControl);
        if (topLevel?.Clipboard is not null)
        {
            var dataTransfer = new DataTransfer();
            dataTransfer.Add(DataTransferItem.CreateText(SupportEmail));
            await topLevel.Clipboard.SetDataAsync(dataTransfer);
        }

        StatusMessage = $"Адрес {SupportEmail} скопирован в буфер обмена.";
    }

    [RelayCommand]
    private void NoOp() { }

    private void ApplyThemeVariant(bool isDark)
    {
        if (Application.Current is not null)
        {
            Application.Current.RequestedThemeVariant = isDark
                ? ThemeVariant.Dark
                : ThemeVariant.Light;
        }
    }
}
