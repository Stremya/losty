using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Losty.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Login {  get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role {  get; set; } = "User";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsBlocked { get; set; } = false;

    [Required]
    [MaxLength(100)]
    public string Email {  get; set; } = string.Empty;


    // навигационные свойства для связей
    public List<Announcement> Announcements { get; set; } = new();
    public List<Report> CreatedReports { get; set; } = new();
    public List<Report> ResolvedReports { get; set; } = new();
    public List<AuditLog> AuditLogs { get; set; } = new(); 
}

