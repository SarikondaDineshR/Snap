using EventMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Infrastructure.Data;

public sealed class EventMemoryDbContext : DbContext
{
    public EventMemoryDbContext(DbContextOptions<EventMemoryDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<MemoryUpload> MemoryUploads => Set<MemoryUpload>();
    public DbSet<GuestWish> GuestWishes => Set<GuestWish>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Slug).HasMaxLength(220).IsRequired();
            entity.Property(e => e.HostName).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(220).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1200);
            entity.Property(e => e.EventDate).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<MemoryUpload>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => new { u.EventId, u.Status, u.CreatedAt });
            entity.Property(u => u.FileName).HasMaxLength(260).IsRequired();
            entity.Property(u => u.FileUrl).HasMaxLength(600).IsRequired();
            entity.Property(u => u.FileType).HasMaxLength(120).IsRequired();
            entity.Property(u => u.UploadedByName).HasMaxLength(160);
            entity.Property(u => u.UploadedByEmailOrPhone).HasMaxLength(180);
            entity.Property(u => u.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.HasOne(u => u.Event)
                .WithMany(e => e.Uploads)
                .HasForeignKey(u => u.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GuestWish>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.HasIndex(w => new { w.EventId, w.CreatedAt });
            entity.Property(w => w.GuestName).HasMaxLength(160);
            entity.Property(w => w.Message).HasMaxLength(1200).IsRequired();
            entity.HasOne(w => w.Event)
                .WithMany(e => e.Wishes)
                .HasForeignKey(w => w.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
