using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;

    [ObservableProperty]
    public partial string DisplayName { get; set; } = "Иван Новиков";

    [ObservableProperty]
    public partial string ContactInfo { get; set; } = "+7 (999) 123-45-67";

    [ObservableProperty]
    public partial string Email { get; set; } = "ivan.novikov@mail.ru";

    [ObservableProperty]
    public partial string PhotoStatusText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ProfileMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string CurrentPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConfirmNewPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PasswordMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsPasswordError { get; set; }

    public ProfileViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
    }

    [RelayCommand]
    private void ChangePhoto()
    {
        PhotoStatusText = "Фото профиля обновлено (мок).";
    }

    [RelayCommand]
    private void Logout()
    {
        _navigation?.NavigateTo<LoginViewModel>();
    }

    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        if (string.IsNullOrWhiteSpace(DisplayName) || string.IsNullOrWhiteSpace(ContactInfo))
        {
            ProfileMessage = "Заполните имя и контактные данные.";
            return;
        }

        await Task.Delay(300);
        ProfileMessage = "Изменения профиля сохранены.";
    }

    [RelayCommand]
    private async Task UpdatePasswordAsync()
    {
        if (string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword))
        {
            IsPasswordError = true;
            PasswordMessage = "Заполните текущий и новый пароль.";
            return;
        }

        if (NewPassword.Length < 4)
        {
            IsPasswordError = true;
            PasswordMessage = "Новый пароль должен содержать минимум 4 символа.";
            return;
        }

        if (NewPassword != ConfirmNewPassword)
        {
            IsPasswordError = true;
            PasswordMessage = "Новые пароли не совпадают.";
            return;
        }

        await Task.Delay(300);
        IsPasswordError = false;
        PasswordMessage = "Пароль успешно обновлён.";
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        ConfirmNewPassword = string.Empty;
    }
}