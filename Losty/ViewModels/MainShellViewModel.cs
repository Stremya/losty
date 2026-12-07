using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Losty.ViewModels;

public partial class MainShellViewModel : ViewModelBase
{
    private readonly INavigationService? _navigation;
    private readonly List<ListingItem> _allItems;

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
    public partial string SelectedCity { get; set; } = "Все города";

    [ObservableProperty]
    public partial string SelectedBranch { get; set; } = "Все филиалы";

    [ObservableProperty]
    public partial string SelectedCategory { get; set; } = "Все категории";

    [ObservableProperty]
    public partial ListingItem? SelectedListing { get; set; }

    [ObservableProperty]
    public partial bool IsDetailsOpen { get; set; }

    [ObservableProperty]
    public partial string? ActionBannerText { get; set; }

    [ObservableProperty]
    public partial bool IsEditOpen { get; set; }

    [ObservableProperty]
    public partial string EditTitle { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditLocation { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditDescription { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditContact { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditPhotoName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? EditPhotoPath { get; set; }

    [ObservableProperty]
    public partial Bitmap? EditPhotoPreview { get; set; }

    [ObservableProperty]
    public partial string? EditErrorMessage { get; set; }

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

    public ObservableCollection<string> Cities { get; } =
        ["Все города", "Москва", "Санкт-Петербург", "Казань"];

    public ObservableCollection<string> Branches { get; } =
        ["Все филиалы", "Главный корпус", "Библиотека", "Столовая", "Спортзал"];

    public ObservableCollection<string> Categories { get; } =
        ["Все категории", "Ключи и документы", "Электроника", "Одежда и личные вещи"];

    public ObservableCollection<ListingItem> Items { get; } = new();

    public MainShellViewModel(INavigationService? navigation = null)
    {
        _navigation = navigation;

        Profile = new ProfileViewModel(navigation);
        Settings = new SettingsViewModel();
        AdminPanel = new AdminPanelViewModel();

        _allItems =
        [
            new ListingItem
            {
                Id = 1,
                Title = "Найдены ключи от шкафчика",
                City = "Москва",
                Branch = "Главный корпус",
                Category = "Ключи и документы",
                Location = "Главный корпус, 2 этаж",
                DateText = "Сегодня, 14:20",
                PublishedText = "Опубликовано: Сегодня, 14:20",
                Description = "Связка из двух ключей с синим брелоком. Оставил на вахте у охраны, можно забрать в любое время.",
                ContactText = "+7 (999) 123-45-67",
                RemainingText = "Осталось 29 дн.",
                IsUrgent = false,
                Section = "AllListings"
            },
            new ListingItem
            {
                Id = 2,
                Title = "Найдены ключи от шкафчика",
                City = "Москва",
                Branch = "Главный корпус",
                Category = "Ключи и документы",
                Location = "Главный корпус, 2 этаж",
                DateText = "Сегодня, 14:20",
                PublishedText = "Опубликовано: Сегодня, 14:20",
                Description = "Ключи от раздевалки с номером 14 на металлическом кольце.",
                ContactText = "+7 (999) 123-45-67",
                RemainingText = "Осталось 3 дн.",
                IsUrgent = true,
                Section = "MyActive"
            },
            new ListingItem
            {
                Id = 3,
                Title = "Потерян студенческий билет",
                City = "Москва",
                Branch = "Библиотека",
                Category = "Ключи и документы",
                Location = "Библиотека, 1 этаж",
                DateText = "Вчера, 17:05",
                PublishedText = "Опубликовано: Вчера, 17:05",
                Description = "Студенческий билет в синей обложке, оставлен за читальным столом.",
                ContactText = "@ivan_novikov",
                RemainingText = "Истекло",
                IsUrgent = false,
                Section = "MyExpired"
            },
            new ListingItem
            {
                Id = 4,
                Title = "Найдены ключи от шкафчика",
                City = "Москва",
                Branch = "Главный корпус",
                Category = "Ключи и документы",
                Location = "Главный корпус, 2 этаж",
                DateText = "Сегодня, 14:20",
                PublishedText = "Опубликовано: Сегодня, 14:20",
                Description = "Связка ключей с номерком от шкафчика в раздевалке.",
                ContactText = "+7 (999) 123-45-67",
                RemainingText = "На проверке",
                IsUrgent = false,
                Section = "MyPending"
            },
            new ListingItem
            {
                Id = 5,
                Title = "Найдены ключи от шкафчика",
                City = "Москва",
                Branch = "Главный корпус",
                Category = "Ключи и документы",
                Location = "Главный корпус, 2 этаж",
                DateText = "Сегодня, 14:20",
                PublishedText = "Опубликовано: Сегодня, 14:20",
                Description = "Дубликат ключа от шкафчика найден на скамейке у входа.",
                ContactText = "+7 (999) 123-45-67",
                RemainingText = "На проверке",
                IsUrgent = false,
                Section = "MyPending"
            },
            new ListingItem
            {
                Id = 6,
                Title = "Потерян термос",
                City = "Казань",
                Branch = "Спортзал",
                Category = "Одежда и личные вещи",
                Location = "Спортзал",
                DateText = "Сегодня, 09:15",
                PublishedText = "Опубликовано: Сегодня, 09:15",
                Description = "Серебристый термос 0.5 л с чёрной крышкой.",
                ContactText = "@losty_support",
                RemainingText = "Осталось 14 дн.",
                IsUrgent = false,
                Section = "AllListings"
            },
            new ListingItem
            {
                Id = 7,
                Title = "Найдены беспроводные наушники",
                City = "Москва",
                Branch = "Главный корпус",
                Category = "Электроника",
                Location = "Главный корпус, 3 этаж",
                DateText = "Сегодня, 12:10",
                PublishedText = "Опубликовано: Сегодня, 12:10",
                Description = "Белый кейс в силиконовом чехле найден на подоконнике у аудитории 305.",
                ContactText = "+7 (999) 123-45-67",
                RemainingText = "Осталось 21 дн.",
                IsUrgent = false,
                Section = "AllListings"
            }
        ];

        ApplyFilter();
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

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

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
            ApplyFilter();
        }
    }

    [RelayCommand]
    private void ToggleFilters() => IsFiltersOpen = !IsFiltersOpen;

    [RelayCommand]
    private void ApplyFiltersPopup()
    {
        IsFiltersOpen = false;
        ApplyFilter();
    }

    [RelayCommand]
    private void ResetFilters()
    {
        SearchQuery = string.Empty;
        SelectedCity = "Все города";
        SelectedBranch = "Все филиалы";
        SelectedCategory = "Все категории";
        IsFiltersOpen = false;
        ApplyFilter();
    }

    [RelayCommand]
    private void OpenDetails(ListingItem? item)
    {
        if (item is null)
        {
            return;
        }

        SelectedListing = item;
        ActionBannerText = null;
        IsDetailsOpen = true;
    }

    [RelayCommand]
    private void CloseDetails()
    {
        IsDetailsOpen = false;
        SelectedListing = null;
        ActionBannerText = null;
    }

    [RelayCommand]
    private async Task CopyContactsAsync(Control? sourceControl)
    {
        if (SelectedListing is null)
        {
            return;
        }

        var topLevel = TopLevel.GetTopLevel(sourceControl);
        if (topLevel?.Clipboard is not null)
        {
            await topLevel.Clipboard.SetTextAsync(SelectedListing.ContactText);
        }

        ActionBannerText = $"Контакты скопированы: {SelectedListing.ContactText}";
    }

    [RelayCommand]
    private void EditListing()
    {
        if (SelectedListing is null)
        {
            return;
        }

        EditTitle = SelectedListing.Title;
        EditLocation = SelectedListing.Location;
        EditDescription = SelectedListing.Description;
        EditContact = SelectedListing.ContactText;
        EditPhotoPreview = SelectedListing.Image;
        EditPhotoPath = SelectedListing.ImagePath;
        EditPhotoName = !string.IsNullOrWhiteSpace(SelectedListing.ImagePath)
            ? Path.GetFileName(SelectedListing.ImagePath)
            : (SelectedListing.Image is not null ? "Прикреплённое фото" : string.Empty);
        EditErrorMessage = null;
        IsEditOpen = true;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditOpen = false;
        EditErrorMessage = null;
    }

    [RelayCommand]
    private async Task PickEditPhotoAsync(Control? sourceControl)
    {
        var topLevel = TopLevel.GetTopLevel(sourceControl);
        if (topLevel?.StorageProvider is null)
        {
            return;
        }

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите фотографию",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Изображения")
                {
                    Patterns = ["*.jpg", "*.jpeg", "*.png", "*.webp"]
                }
            ]
        });

        var file = files.Count > 0 ? files[0] : null;
        if (file is null)
        {
            return;
        }

        await using var stream = await file.OpenReadAsync();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        EditPhotoPreview = new Bitmap(memoryStream);
        EditPhotoName = file.Name;
        EditPhotoPath = file.TryGetLocalPath();
        EditErrorMessage = null;
    }

    [RelayCommand]
    private void ClearEditPhoto()
    {
        EditPhotoPreview = null;
        EditPhotoPath = null;
        EditPhotoName = string.Empty;
    }

    [RelayCommand]
    private void SaveEdit()
    {
        if (SelectedListing is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(EditTitle))
        {
            EditErrorMessage = "Укажите заголовок объявления.";
            return;
        }

        if (string.IsNullOrWhiteSpace(EditLocation))
        {
            EditErrorMessage = "Укажите место нахождения.";
            return;
        }

        if (string.IsNullOrWhiteSpace(EditContact))
        {
            EditErrorMessage = "Укажите контактные данные.";
            return;
        }

        var current = SelectedListing;
        var updated = new ListingItem
        {
            Id = current.Id,
            Title = EditTitle.Trim(),
            City = current.City,
            Branch = current.Branch,
            Category = current.Category,
            Location = EditLocation.Trim(),
            DateText = current.DateText,
            PublishedText = current.PublishedText,
            Description = string.IsNullOrWhiteSpace(EditDescription)
                ? "Описание не указано."
                : EditDescription.Trim(),
            ContactText = EditContact.Trim(),
            RemainingText = current.RemainingText,
            IsUrgent = current.IsUrgent,
            Section = current.Section,
            ImagePath = EditPhotoPath,
            Image = EditPhotoPreview
        };

        var index = _allItems.IndexOf(current);
        if (index >= 0)
        {
            _allItems[index] = updated;
        }

        SelectedListing = updated;
        IsEditOpen = false;
        EditErrorMessage = null;
        ActionBannerText = "Изменения сохранены.";
        ApplyFilter();
    }

    [RelayCommand]
    private void ReportListing()
    {
        ActionBannerText = "Жалоба на объявление отправлена (мок).";
    }

    [RelayCommand]
    private void CreateListing()
    {
        CreateModal = new CreateListingModalViewModel(
            onCreated: newItem =>
            {
                _allItems.Insert(0, newItem);
                ApplyFilter();
            },
            onClose: () => CreateModal = null);
    }

    private void ApplyFilter()
    {
        IEnumerable<ListingItem> query = SelectedSectionKey == "AllListings"
            ? _allItems
            : _allItems.Where(x => x.Section == SelectedSectionKey);

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var term = SearchQuery.Trim();
            query = query.Where(x =>
                x.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedCity != "Все города")
        {
            query = query.Where(x => x.City == SelectedCity);
        }

        if (SelectedBranch != "Все филиалы")
        {
            query = query.Where(x => x.Branch == SelectedBranch);
        }

        if (SelectedCategory != "Все категории")
        {
            query = query.Where(x => x.Category == SelectedCategory);
        }

        var result = query.ToList();
        Items.Clear();
        foreach (var item in result)
        {
            Items.Add(item);
        }

        IsEmptyState = Items.Count == 0;
    }
}