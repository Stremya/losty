using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Losty.ViewModels;

public partial class CreateListingModalViewModel : ViewModelBase
{
    private readonly Action _onClose;

    [ObservableProperty]
    public partial int Step { get; set; } = 1;

    [ObservableProperty]
    public partial string Title { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Location { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Contact { get; set; } = string.Empty;

    public bool IsStep1 => Step == 1;
    public bool IsStep2 => Step == 2;
    public string HeaderTitle => Step == 1 ? "Новое объявление - 1/2" : "Новое объявление - 2/2";

    public CreateListingModalViewModel(Action onClose)
    {
        _onClose = onClose;
    }

    partial void OnStepChanged(int value)
    {
        OnPropertyChanged(nameof(IsStep1));
        OnPropertyChanged(nameof(IsStep2));
        OnPropertyChanged(nameof(HeaderTitle));
    }

    [RelayCommand]
    private void NextStep() => Step = 2;

    [RelayCommand]
    private void Close() => _onClose();
}