using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; }

    [ObservableProperty]
    public partial bool IsRulesExpanded { get; set; }

    [RelayCommand]
    private void SetLightTheme() => IsDarkTheme = false;

    [RelayCommand]
    private void SetDarkTheme() => IsDarkTheme = true;

    [RelayCommand]
    private void ToggleRules() => IsRulesExpanded = !IsRulesExpanded;

    [RelayCommand]
    private void NoOp() { }
}