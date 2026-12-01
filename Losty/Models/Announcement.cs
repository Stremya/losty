using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Losty.Models;

public class Announcement
{
    [Key]
    public int Id { get; set; }

    public int AuthorId { get; set; }
    public User? Author { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ContactInfo {  get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImagePath {  get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string Status {  get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime ExpiresAt {  get; set; } = DateTime.Now.AddDays(30);
}

