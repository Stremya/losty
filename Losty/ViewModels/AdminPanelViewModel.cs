using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Models;

namespace Losty.ViewModels;

public partial class AdminPanelViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string SelectedTab { get; set; } = "Complaints";

    [ObservableProperty]
    public partial string StatusBanner { get; set; } = string.Empty;

    public ObservableCollection<ComplaintRow> Complaints { get; } = new();
    public ObservableCollection<ModerationRow> PendingItems { get; } = new();
    public ObservableCollection<AuditLogRow> AuditLogs { get; } = new();
    public ObservableCollection<UserCityRow> UsersAndCities { get; } = new();

    public int ComplaintsCount => Complaints.Count;
    public int PendingCount => PendingItems.Count;
    public string ComplaintsTabText => $"Жалобы ({ComplaintsCount})";
    public string PendingTabText => $"На проверке ({PendingCount})";

    public bool IsComplaintsTab => SelectedTab == "Complaints";
    public bool IsAuditTab => SelectedTab == "Audit";
    public bool IsUsersTab => SelectedTab == "Users";
    public bool IsPendingTab => SelectedTab == "Pending";

    public AdminPanelViewModel()
    {
        Complaints.Add(new ComplaintRow
        {
            Id = 1,
            ListingTitle = "Найдены ключи от шкафчика",
            Reason = "Спам / дубликат",
            Sender = "alex_ivanov",
            Status = "Открыт"
        });
        Complaints.Add(new ComplaintRow
        {
            Id = 2,
            ListingTitle = "Найдена мойва в шкафчике",
            Reason = "Мошенничество",
            Sender = "vanya_novikov",
            Status = "Открыт"
        });
        Complaints.Add(new ComplaintRow
        {
            Id = 3,
            ListingTitle = "Найдена кепочка крэйона",
            Reason = "Неактуальный пост",
            Sender = "rama_filelipov",
            Status = "Открыт"
        });

        PendingItems.Add(new ModerationRow
        {
            Id = 10,
            ListingTitle = "Найден студенческий билет",
            CategoryAndBranch = "Документы • Главный корпус",
            Sender = "alex_ivanov",
            DateText = "Сегодня, 15:10"
        });

        AuditLogs.Add(new AuditLogRow
        {
            Timestamp = "Сегодня, 15:12",
            Actor = "admin",
            Action = "Открыта очередь проверки объявлений"
        });
        AuditLogs.Add(new AuditLogRow
        {
            Timestamp = "Сегодня, 14:40",
            Actor = "alex_ivanov",
            Action = "Подана жалоба на объявление «Найдены ключи от шкафчика»"
        });

        UsersAndCities.Add(new UserCityRow { Username = "alex_ivanov", City = "Москва", Role = "Пользователь" });
        UsersAndCities.Add(new UserCityRow { Username = "vanya_novikov", City = "Москва", Role = "Пользователь" });
        UsersAndCities.Add(new UserCityRow { Username = "rama_filelipov", City = "Казань", Role = "Пользователь" });
    }

    partial void OnSelectedTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsComplaintsTab));
        OnPropertyChanged(nameof(IsAuditTab));
        OnPropertyChanged(nameof(IsUsersTab));
        OnPropertyChanged(nameof(IsPendingTab));
        StatusBanner = string.Empty;
    }

    private void RefreshCounters()
    {
        OnPropertyChanged(nameof(ComplaintsCount));
        OnPropertyChanged(nameof(PendingCount));
        OnPropertyChanged(nameof(ComplaintsTabText));
        OnPropertyChanged(nameof(PendingTabText));
    }

    [RelayCommand]
    private void SelectTab(string tab) => SelectedTab = tab;

    [RelayCommand]
    private void EditComplaint(ComplaintRow? row)
    {
        if (row is null)
        {
            return;
        }

        StatusBanner = $"Редактирование жалобы по объявлению «{row.ListingTitle}» (мок).";
    }

    [RelayCommand]
    private void DeleteComplaint(ComplaintRow? row)
    {
        if (row is null)
        {
            return;
        }

        Complaints.Remove(row);
        RefreshCounters();
        StatusBanner = $"Жалоба по «{row.ListingTitle}» удалена.";
    }

    [RelayCommand]
    private void ApproveModeration(ModerationRow? row)
    {
        if (row is null)
        {
            return;
        }

        PendingItems.Remove(row);
        RefreshCounters();
        StatusBanner = $"Объявление «{row.ListingTitle}» одобрено и опубликовано.";
    }

    [RelayCommand]
    private void RejectModeration(ModerationRow? row)
    {
        if (row is null)
        {
            return;
        }

        PendingItems.Remove(row);
        RefreshCounters();
        StatusBanner = $"Объявление «{row.ListingTitle}» отклонено.";
    }
}