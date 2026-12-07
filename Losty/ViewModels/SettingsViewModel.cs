using Avalonia;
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

    public SettingsViewModel()
    {
        // При открытии настроек синхронизация состояния переключателя с текущей темой окна
        IsDarkTheme = Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
    }

    // Автоматически вызывается пакетом CommunityToolkit.Mvvm, когда меняется IsDarkTheme
    partial void OnIsDarkThemeChanged(bool value)
    {
        if (Application.Current is not null)
        {
            Application.Current.RequestedThemeVariant = value
                ? ThemeVariant.Dark
                : ThemeVariant.Light;
        }
    }

    [RelayCommand]
    private void SetLightTheme() 
    { 
        IsDarkTheme = false;
        Application.Current.RequestedThemeVariant = ThemeVariant.Light;
    }

    [RelayCommand]
    private void SetDarkTheme() 
    { 
        IsDarkTheme = true;
        Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
    }

    [RelayCommand]
    private void ToggleRules() => IsRulesExpanded = !IsRulesExpanded;

    [RelayCommand]
    private void NoOp() { }
}