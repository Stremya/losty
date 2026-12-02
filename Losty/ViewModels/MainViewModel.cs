using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Losty.ViewModels;

public partial class MainViewModel : ViewModelBase, INavigationService
{
    private readonly Dictionary<Type, Func<ViewModelBase>> _factories;

    [ObservableProperty]
    public partial ViewModelBase CurrentViewModel { get; set; }

    public MainViewModel()
    {
        _factories = new Dictionary<Type, Func<ViewModelBase>>
        {
            [typeof(LoginViewModel)] = () => new LoginViewModel(this),
            [typeof(RegisterViewModel)] = () => new RegisterViewModel(this),
            [typeof(ForgotPasswordViewModel)] = () => new ForgotPasswordViewModel(this),
       //     [typeof(MainShellViewModel)] = () => new MainShellViewModel(this),
       //     [typeof(SettingsViewModel)] = () => new SettingsViewModel(),
        };

        CurrentViewModel = _factories[typeof(LoginViewModel)]();
    }

    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
    {
        if (_factories.TryGetValue(typeof(TViewModel), out var factory))
        {
            CurrentViewModel = factory();
        }
    }
}
