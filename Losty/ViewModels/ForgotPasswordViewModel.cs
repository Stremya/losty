using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class ForgotPasswordViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    [ObservableProperty]
    public partial string? StatusMessage { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCodeCommand))]
    public partial bool IsBusy { get; set; }

    public ForgotPasswordViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
    }

    partial void OnPhoneChanged(string value)
    {
        ErrorMessage = null;
        StatusMessage = null;
    }

    private bool CanSendCode() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanSendCode))]
    private async Task SendCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(Phone))
        {
            ErrorMessage = "Введите номер телефона от аккаунта.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        StatusMessage = null;

        try
        {
            await Task.Delay(500);

            StatusMessage = "Код подтверждения отправлен (мок).";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void BackToLogin()
    {
        _navigation?.NavigateTo<LoginViewModel>();
    }
}