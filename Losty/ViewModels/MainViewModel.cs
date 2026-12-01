using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Data;
using Losty.Models;

namespace Losty.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // Свойство которое хранит текущий открытый экран
    [ObservableProperty]
    private ViewModelBase _currentPage;

    // Текущий авторизованный пользователь
    [ObservableProperty]
    private User? _currentUser;

    // Доступ к бд для всех экранов
    public AppDbContext Db { get; }

    public MainViewModel()
    {
        Db = new AppDbContext();

        _currentPage = new LoginViewModel(this);
    }

    // Методы навигации
    public void NavigateTo(ViewModelBase page)
    {
        CurrentPage = page;
    }

    [RelayCommand]
    public void Logout()
    {
        CurrentUser = null;
        CurrentPage = new LoginViewModel(this);
    }
}
