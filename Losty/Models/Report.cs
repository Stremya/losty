using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Losty.Models;

public class Report
{
    [Key]
    public int Id { get; set; }

    public int ReporterId { get; set; }
    public User? Reporter {  get; set; }
    
    public int ResolvedById { get; set; }
    public User? ResolvedBy { get; set; }

    [Required]
    [MaxLength(50)]
    public string TargetType { get; set; } = string.Empty;

    public int TargetId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string? Comment { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Status {  get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

