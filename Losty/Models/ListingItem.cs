using Avalonia.Media.Imaging;

namespace Losty.Models;

public sealed class ListingItem
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string City { get; init; } = "Москва";
    public string Branch { get; init; } = "Главный корпус";
    public string Category { get; init; } = "Ключи и документы";
    public string Location { get; init; } = string.Empty;
    public string DateText { get; init; } = string.Empty;
    public string PublishedText { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ContactText { get; init; } = string.Empty;
    public string RemainingText { get; init; } = string.Empty;
    public bool IsUrgent { get; init; }
    public string Section { get; init; } = "AllListings";
    public string? ImagePath { get; init; }
    public Bitmap? Image { get; init; }
}