using CommunityToolkit.Mvvm.ComponentModel;

namespace Losty.ViewModels;

internal class LoginViewModel : ViewModelBase
{
    private readonly MainViewModel _main;
    public LoginViewModel(MainViewModel main) => _main = main;
}

