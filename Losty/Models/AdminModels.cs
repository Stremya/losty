namespace Losty.Models;

public sealed class ComplaintRow
{
    public int Id { get; init; }
    public string ListingTitle { get; set; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string Sender { get; init; } = string.Empty;
    public string Status { get; set; } = "Открыт";
}

public sealed class ModerationRow
{
    public int Id { get; init; }
    public string ListingTitle { get; init; } = string.Empty;
    public string CategoryAndBranch { get; init; } = string.Empty;
    public string Sender { get; init; } = string.Empty;
    public string DateText { get; init; } = string.Empty;
}

public sealed class AuditLogRow
{
    public string Timestamp { get; init; } = string.Empty;
    public string Actor { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
}

public sealed class UserCityRow
{
    public string Username { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Role { get; init; } = "Пользователь";
}