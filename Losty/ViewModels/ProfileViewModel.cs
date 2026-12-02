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

    public ProfileViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
    }

    [RelayCommand]
    private void Logout() => _navigation?.NavigateTo<LoginViewModel>();

    [RelayCommand]
    private void NoOp() { }
}