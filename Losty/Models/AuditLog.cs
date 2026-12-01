using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Losty.Models;

public class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int AdminId { get; set; }
    public User? Admin { get; set; }

    [Required]
    [MaxLength(50)]
    public string EntityType { get; set; } = string.Empty;

    public int EntityId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Action {  get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Details { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.Now;
}

