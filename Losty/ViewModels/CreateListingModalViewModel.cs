using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Losty.Models;

namespace Losty.ViewModels;

public partial class CreateListingModalViewModel : ViewModelBase
{
    private readonly Action<ListingItem> _onCreated;
    private readonly Action _onClose;

    [ObservableProperty]
    public partial int Step { get; set; } = 1;

    [ObservableProperty]
    public partial string SelectedPhotoName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? SelectedPhotoPath { get; set; }

    [ObservableProperty]
    public partial Bitmap? SelectedPhotoPreview { get; set; }

    [ObservableProperty]
    public partial string Title { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Location { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Contact { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public bool IsStep1 => Step == 1;
    public bool IsStep2 => Step == 2;
    public string HeaderTitle => Step == 1 ? "Новое объявление - 1/2" : "Новое объявление - 2/2";

    public CreateListingModalViewModel(Action<ListingItem> onCreated, Action onClose)
    {
        _onCreated = onCreated;
        _onClose = onClose;
    }

    partial void OnStepChanged(int value)
    {
        OnPropertyChanged(nameof(IsStep1));
        OnPropertyChanged(nameof(IsStep2));
        OnPropertyChanged(nameof(HeaderTitle));
        ErrorMessage = null;
    }

    [RelayCommand]
    private async Task PickPhotoAsync(Control? sourceControl)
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

        SelectedPhotoPreview = new Bitmap(memoryStream);
        SelectedPhotoName = file.Name;
        SelectedPhotoPath = file.TryGetLocalPath();
        ErrorMessage = null;
    }

    [RelayCommand]
    private void ClearPhoto()
    {
        SelectedPhotoPreview = null;
        SelectedPhotoName = string.Empty;
        SelectedPhotoPath = null;
    }

    [RelayCommand]
    private void NextStep()
    {
        Step = 2;
    }

    [RelayCommand]
    private void Cancel()
    {
        _onClose();
    }

    [RelayCommand]
    private void Publish()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "Укажите заголовок объявления.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Location))
        {
            ErrorMessage = "Укажите место нахождения.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Contact))
        {
            ErrorMessage = "Укажите контактные данные.";
            return;
        }

        var item = new ListingItem
        {
            Id = Random.Shared.Next(100, 9999),
            Title = Title.Trim(),
            Location = Location.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? "Описание не указано." : Description.Trim(),
            ContactText = Contact.Trim(),
            DateText = "Только что",
            PublishedText = "Опубликовано: Только что",
            RemainingText = "На проверке",
            Section = "MyPending",
            ImagePath = SelectedPhotoPath,
            Image = SelectedPhotoPreview
        };

        _onCreated(item);
        _onClose();
    }
}