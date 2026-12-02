using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class RegisterViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;

    [ObservableProperty]
    public partial string FullName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Login { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConfirmPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    public partial bool IsBusy { get; set; }

    public RegisterViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
    }

    partial void OnFullNameChanged(string value) => ErrorMessage = null;
    partial void OnLoginChanged(string value) => ErrorMessage = null;
    partial void OnPhoneChanged(string value) => ErrorMessage = null;
    partial void OnPasswordChanged(string value) => ErrorMessage = null;
    partial void OnConfirmPasswordChanged(string value) => ErrorMessage = null;

    private bool CanRegister() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanRegister))]
    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "Введите ФИО.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Login))
        {
            ErrorMessage = "Введите логин.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Phone))
        {
            ErrorMessage = "Введите номер телефона.";
            return;
        }

        if (string.IsNullOrEmpty(Password) || Password.Length < 4)
        {
            ErrorMessage = "Пароль должен содержать минимум 4 символа.";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            // Мок-задержка до подключения реального сервиса регистрации / EF Core
            await Task.Delay(500);

            // После успешной регистрации переводим на экран входа (или на главный экран)
            _navigation?.NavigateTo<LoginViewModel>();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void GoToLogin()
    {
        _navigation?.NavigateTo<LoginViewModel>();
    }
}