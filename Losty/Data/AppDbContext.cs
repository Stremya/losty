using Losty.Models;
using Microsoft.EntityFrameworkCore;

namespace Losty.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=localhost;Database=LostyDb;Trusted_Connection=true;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // настройка таблицы Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Login).IsUnique();
            entity.HasIndex(u => u.PhoneNumber).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.Role).HasDefaultValue("User");
            entity.Property(u => u.IsBlocked).HasDefaultValue(false);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");

            // добавление ограничений для таблицы Users
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Users_Login", "Login <> ''");
                t.HasCheckConstraint("CK_Users_PhoneNumber", "PhoneNumber <> ''");
                t.HasCheckConstraint("CK_Users_Email", "Email <> ''");
                t.HasCheckConstraint("CK_Users_Role", "Role IN ('User', 'Admin')");
            });
        });

        // настройка таблицы Announcements
        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.Property(a => a.Status).HasDefaultValue("Pending");
            entity.Property(a => a.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.Property(a => a.ExpiresAt).HasDefaultValueSql("DATEADD(DAY, 30, GETDATE())");

            // добавление ограничений для таблицы Announcements
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Announcements_Title", "LEN(Title) >= 5");
                t.HasCheckConstraint("CK_Announcements_Location", "Location <> ''");
                t.HasCheckConstraint("CK_Announcements_ContactInfo", "ContactInfo <> ''");
                t.HasCheckConstraint("CK_Announcements_Status", "Status IN ('Active', 'Returned', 'Expired', 'Blocked', 'Pending')");
            });
        });

        // настройка таблицы Reports
        modelBuilder.Entity<Report>(entity => 
        {
            entity.Property(r => r.Status).HasDefaultValue("Pending");
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("GETDATE()");

            // чтобы EF не путался в двух FK
            entity.HasOne(r => r.Reporter)
                .WithMany(u => u.CreatedReports)
                .HasForeignKey(r => r.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.ResolvedBy)
                .WithMany(u => u.ResolvedReports)
                .HasForeignKey(r => r.ResolvedById)
                .OnDelete(DeleteBehavior.Restrict);

            // добавление ограничений для таблицы Reports
            entity.ToTable(t => 
            {
                t.HasCheckConstraint("CK_Reports_TargetType", "TargetType <> ''");
                t.HasCheckConstraint("CK_Reports_Reason", "Reason <> ''");
                t.HasCheckConstraint("CK_Reports_Status", "Status IN ('Pending', 'Approved', 'Rejected')");
            });
        });

        // настройка таблицы AuditLogs
        modelBuilder.Entity<AuditLog>(entity => 
        {
            entity.Property(a => a.Timestamp).HasDefaultValueSql("GETDATE()");

            // добавление ограничений для таблицы AuditLogs
            entity.ToTable(t => 
            {
                t.HasCheckConstraint("CK_AuditLogs_EntityType", "EntityType <> ''");
                t.HasCheckConstraint("CK_AuditLogs_Action", "Action <> ''");
            });
        });
    }
}

