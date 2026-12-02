using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Models;

namespace Losty.ViewModels;

public partial class AdminPanelViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string SelectedTab { get; set; } = "Complaints";

    public ObservableCollection<ComplaintRow> Complaints { get; } =
    [
        new() { ListingTitle = "Найдены ключи от шкафчика", Reason = "Спам / дубликат", Sender = "alex_ivanov" },
        new() { ListingTitle = "Найдена мойва в шкафчике", Reason = "Мошенничество", Sender = "vanya_novikov" },
        new() { ListingTitle = "Найдена кепочка крэйона", Reason = "Неактуальный пост", Sender = "rama_filelipov" }
    ];

    public ObservableCollection<ModerationRow> PendingItems { get; } =
    [
        new() { ListingTitle = "Найден студенческий билет", CategoryAndBranch = "Документы • Главный корпус", Sender = "alex_ivanov", DateText = "Сегодня, 15:10" }
    ];

    public ObservableCollection<AuditLogRow> AuditLogs { get; } =
    [
        new() { Timestamp = "Сегодня, 15:12", Actor = "admin", Action = "Открыта очередь проверки объявлений" }
    ];

    public ObservableCollection<UserCityRow> UsersAndCities { get; } =
    [
        new() { Username = "alex_ivanov", City = "Москва", Role = "Пользователь" }
    ];

    public string ComplaintsTabText => $"Жалобы ({Complaints.Count})";
    public string PendingTabText => $"На проверке ({PendingItems.Count})";

    public bool IsComplaintsTab => SelectedTab == "Complaints";
    public bool IsAuditTab => SelectedTab == "Audit";
    public bool IsUsersTab => SelectedTab == "Users";
    public bool IsPendingTab => SelectedTab == "Pending";

    partial void OnSelectedTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsComplaintsTab));
        OnPropertyChanged(nameof(IsAuditTab));
        OnPropertyChanged(nameof(IsUsersTab));
        OnPropertyChanged(nameof(IsPendingTab));
    }

    [RelayCommand]
    private void SelectTab(string tab) => SelectedTab = tab;

    [RelayCommand]
    private void NoOp() { }
}