using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Models;

namespace Losty.ViewModels;

public partial class MainShellViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;

    public ProfileViewModel Profile { get; }
    public SettingsViewModel Settings { get; }
    public AdminPanelViewModel AdminPanel { get; }

    [ObservableProperty]
    public partial string SelectedSectionKey { get; set; } = "AllListings";

    [ObservableProperty]
    public partial string SectionTitle { get; set; } = "Актуальные объявления";

    [ObservableProperty]
    public partial string SearchQuery { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsMyListingsExpanded { get; set; } = true;

    [ObservableProperty]
    public partial bool IsEmptyState { get; set; }

    [ObservableProperty]
    public partial bool IsFiltersOpen { get; set; }

    [ObservableProperty]
    public partial ListingItem? SelectedListing { get; set; }

    [ObservableProperty]
    public partial bool IsDetailsOpen { get; set; }

    [ObservableProperty]
    public partial CreateListingModalViewModel? CreateModal { get; set; }

    public bool IsListingsView => SelectedSectionKey is "AllListings" or "MyActive" or "MyExpired" or "MyPending";
    public bool IsProfileView => SelectedSectionKey == "Profile";
    public bool IsAdminView => SelectedSectionKey == "Admin";
    public bool IsSettingsView => SelectedSectionKey == "Settings";

    public bool IsAllListingsSelected => SelectedSectionKey == "AllListings";
    public bool IsMyActiveSelected => SelectedSectionKey == "MyActive";
    public bool IsMyExpiredSelected => SelectedSectionKey == "MyExpired";
    public bool IsMyPendingSelected => SelectedSectionKey == "MyPending";
    public bool IsProfileSelected => SelectedSectionKey == "Profile";
    public bool IsAdminSelected => SelectedSectionKey == "Admin";
    public bool IsSettingsSelected => SelectedSectionKey == "Settings";

    public ObservableCollection<ListingItem> Items { get; } = new();

    public MainShellViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;
        Profile = new ProfileViewModel(navigation);
        Settings = new SettingsViewModel();
        AdminPanel = new AdminPanelViewModel();

        LoadMockCards("AllListings");
    }

    partial void OnSelectedSectionKeyChanged(string value)
    {
        OnPropertyChanged(nameof(IsListingsView));
        OnPropertyChanged(nameof(IsProfileView));
        OnPropertyChanged(nameof(IsAdminView));
        OnPropertyChanged(nameof(IsSettingsView));

        OnPropertyChanged(nameof(IsAllListingsSelected));
        OnPropertyChanged(nameof(IsMyActiveSelected));
        OnPropertyChanged(nameof(IsMyExpiredSelected));
        OnPropertyChanged(nameof(IsMyPendingSelected));
        OnPropertyChanged(nameof(IsProfileSelected));
        OnPropertyChanged(nameof(IsAdminSelected));
        OnPropertyChanged(nameof(IsSettingsSelected));

        IsFiltersOpen = false;
    }

    [RelayCommand]
    private void ToggleMyListings() => IsMyListingsExpanded = !IsMyListingsExpanded;

    [RelayCommand]
    private void SelectSection(string sectionKey)
    {
        SelectedSectionKey = sectionKey;
        SectionTitle = sectionKey switch
        {
            "AllListings" => "Актуальные объявления",
            "MyActive" => "Мои объявления — Текущие",
            "MyExpired" => "Мои объявления — Истекшие",
            "MyPending" => "Мои объявления — На проверке",
            "Profile" => "Профиль",
            "Admin" => "Панель администратора",
            "Settings" => "Настройки",
            _ => "Losty"
        };

        if (IsListingsView)
        {
            LoadMockCards(sectionKey);
        }
    }

    [RelayCommand]
    private void ToggleFilters() => IsFiltersOpen = !IsFiltersOpen;

    [RelayCommand]
    private void ApplyFiltersPopup() => IsFiltersOpen = false;

    [RelayCommand]
    private void ResetFilters()
    {
        SearchQuery = string.Empty;
        IsFiltersOpen = false;
        IsEmptyState = false;
        LoadMockCards(SelectedSectionKey);
    }

    [RelayCommand]
    private void ToggleEmptyStateMock() => IsEmptyState = !IsEmptyState;

    [RelayCommand]
    private void OpenDetails(ListingItem? item)
    {
        if (item is null)
        {
            return;
        }

        SelectedListing = item;
        IsDetailsOpen = true;
    }

    [RelayCommand]
    private void CloseDetails() => IsDetailsOpen = false;

    [RelayCommand]
    private void CreateListing() =>
    CreateModal = new CreateListingModalViewModel(() => CreateModal = null);

    private void LoadMockCards(string sectionKey)
    {
        IsEmptyState = false;
        Items.Clear();

        var badge = sectionKey switch
        {
            "MyActive" => "Осталось 28 дн.",
            "MyExpired" => "Истекло",
            "MyPending" => "На проверке",
            _ => "Осталось 29 дн."
        };

        Items.Add(new ListingItem
        {
            Id = 1,
            Title = "Найдены ключи от шкафчика",
            Location = "Главный корпус, 2 этаж",
            DateText = "Сегодня, 14:20",
            PublishedText = "Опубликовано: Сегодня, 14:20",
            Description = "Связка из двух ключей с синим брелоком. Оставил на вахте у охраны, можно забрать в любое время.",
            ContactText = "+7 (999) 123-45-67",
            RemainingText = badge
        });

        Items.Add(new ListingItem
        {
            Id = 2,
            Title = "Найдены ключи от шкафчика",
            Location = "Главный корпус, 2 этаж",
            DateText = "Сегодня, 14:20",
            PublishedText = "Опубликовано: Сегодня, 14:20",
            Description = "Связка из двух ключей с синим брелоком. Оставил на вахте у охраны, можно забрать в любое время.",
            ContactText = "+7 (999) 123-45-67",
            RemainingText = sectionKey == "MyActive" ? "Осталось 3 дн." : badge
        });
    }
}