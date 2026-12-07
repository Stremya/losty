using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class MainViewModel : ViewModelBase, INavigationService
{
    private readonly Dictionary<Type, Func<ViewModelBase>> _factories;
    private CancellationTokenSource? _toastCts;

    [ObservableProperty]
    public partial ViewModelBase CurrentViewModel { get; set; }

    [ObservableProperty]
    public partial string StatusText { get; set; } = "Готово";

    [ObservableProperty]
    public partial string CurrentSectionName { get; set; } = "Авторизация";

    [ObservableProperty]
    public partial string ConnectionStatus { get; set; } = "БД: локальный режим";

    [ObservableProperty]
    public partial bool IsStatusBarVisible { get; set; } = true;

    [ObservableProperty]
    public partial bool IsAboutDialogOpen { get; set; }

    [ObservableProperty]
    public partial string? ToastMessage { get; set; }

    public string AppVersion => "v0.1.0-dev";

    public MainViewModel()
    {
        _factories = new Dictionary<Type, Func<ViewModelBase>>
        {
            [typeof(LoginViewModel)] = () => new LoginViewModel(this),
            [typeof(RegisterViewModel)] = () => new RegisterViewModel(this),
            [typeof(ForgotPasswordViewModel)] = () => new ForgotPasswordViewModel(this),
            [typeof(MainShellViewModel)] = () => new MainShellViewModel(this),
            [typeof(SettingsViewModel)] = () => new SettingsViewModel(),
        };

        CurrentViewModel = _factories[typeof(LoginViewModel)]();
        UpdateSectionInfo(typeof(LoginViewModel));
    }

    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
    {
        if (_factories.TryGetValue(typeof(TViewModel), out var factory))
        {
            CurrentViewModel = factory();
            UpdateSectionInfo(typeof(TViewModel));
            StatusText = $"Открыт раздел: {CurrentSectionName}";
        }
    }

    private void UpdateSectionInfo(Type viewModelType)
    {
        CurrentSectionName = viewModelType.Name switch
        {
            nameof(LoginViewModel) => "Авторизация",
            nameof(RegisterViewModel) => "Регистрация",
            nameof(ForgotPasswordViewModel) => "Восстановление пароля",
            nameof(MainShellViewModel) => "Каталог и навигация",
            nameof(SettingsViewModel) => "Настройки",
            _ => "Losty"
        };
    }

    [RelayCommand]
    private void GoToMainShell()
    {
        NavigateTo<MainShellViewModel>();
        ShowToast("Переход на главный экран");
    }

    [RelayCommand]
    private void GoToLogin()
    {
        NavigateTo<LoginViewModel>();
        ShowToast("Открыт экран входа");
    }

    [RelayCommand]
    public void ToggleTheme()
    {
        if (Application.Current is null)
            return;

        var isDark = Application.Current.ActualThemeVariant == ThemeVariant.Dark;
        Application.Current.RequestedThemeVariant = isDark ? ThemeVariant.Light : ThemeVariant.Dark;

        var themeName = isDark ? "Светлая тема" : "Тёмная тема";
        StatusText = $"Применена: {themeName}";
        ShowToast($"Включена {themeName.ToLowerInvariant()}");
    }

    [RelayCommand]
    private void ToggleStatusBar()
    {
        IsStatusBarVisible = !IsStatusBarVisible;
    }

    [RelayCommand]
    private void OpenAbout()
    {
        IsAboutDialogOpen = true;
    }

    [RelayCommand]
    private void CloseAbout()
    {
        IsAboutDialogOpen = false;
    }

    [RelayCommand]
    private void ExitApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }

    public async void ShowToast(string message)
    {
        _toastCts?.Cancel();
        _toastCts = new CancellationTokenSource();
        var token = _toastCts.Token;

        ToastMessage = message;

        try
        {
            await Task.Delay(3000, token);
            ToastMessage = null;
        }
        catch (TaskCanceledException)
        {
        }
    }
}
