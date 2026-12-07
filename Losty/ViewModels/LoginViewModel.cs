using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;
    private string _identifier = string.Empty;
    private string _password = string.Empty;
    private string? _errorMessage;
    private bool _isBusy;

    public LoginViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
        LoginCommand = new AsyncRelayCommand(LoginAsync, () => !IsBusy);
        ForgotPasswordCommand = new RelayCommand(OnForgotPassword);
        RegisterCommand = new RelayCommand(OnRegister);
    }

    public string Identifier
    {
        get => _identifier;
        set
        {
            if (SetProperty(ref _identifier, value))
            {
                ErrorMessage = null;
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ErrorMessage = null;
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                LoginCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public IAsyncRelayCommand LoginCommand { get; }
    public IRelayCommand ForgotPasswordCommand { get; }
    public IRelayCommand RegisterCommand { get; }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Identifier))
        {
            ErrorMessage = "Введите логин, телефон или email.";
            return;
        }

        if (string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Введите пароль.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await Task.Delay(500);

            if (Password.Length < 3)
            {
                ErrorMessage = "Неверный логин или пароль.";
                return;
            }

            _navigation?.NavigateTo<MainShellViewModel>();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnForgotPassword()
    {
        _navigation?.NavigateTo<ForgotPasswordViewModel>();
    }

    private void OnRegister()
    {
        _navigation?.NavigateTo<RegisterViewModel>();
    }
}
