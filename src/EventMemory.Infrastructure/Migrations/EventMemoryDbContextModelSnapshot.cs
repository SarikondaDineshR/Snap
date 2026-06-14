using EventMemory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace EventMemory.Infrastructure.Migrations;

[DbContext(typeof(EventMemoryDbContext))]
public partial class EventMemoryDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("EventMemory.Domain.Entities.Event", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Description").HasMaxLength(1200).HasColumnType("character varying(1200)");
            b.Property<DateOnly>("EventDate").HasColumnType("date");
            b.Property<string>("HostName").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("Location").IsRequired().HasMaxLength(220).HasColumnType("character varying(220)");
            b.Property<string>("Name").IsRequired().HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("Slug").IsRequired().HasMaxLength(220).HasColumnType("character varying(220)");
            b.HasKey("Id");
            b.HasIndex("Slug").IsUnique();
            b.ToTable("Events");
        });

        modelBuilder.Entity("EventMemory.Domain.Entities.GuestWish", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("EventId").HasColumnType("uuid");
            b.Property<string>("GuestName").HasMaxLength(160).HasColumnType("character varying(160)");
            b.Property<string>("Message").IsRequired().HasMaxLength(1200).HasColumnType("character varying(1200)");
            b.HasKey("Id");
            b.HasIndex("EventId", "CreatedAt");
            b.ToTable("GuestWishes");
        });

        modelBuilder.Entity("EventMemory.Domain.Entities.MemoryUpload", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("EventId").HasColumnType("uuid");
            b.Property<string>("FileName").IsRequired().HasMaxLength(260).HasColumnType("character varying(260)");
            b.Property<string>("FileType").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<string>("FileUrl").IsRequired().HasMaxLength(600).HasColumnType("character varying(600)");
            b.Property<string>("Status").IsRequired().HasMaxLength(40).HasColumnType("character varying(40)");
            b.Property<string>("UploadedByEmailOrPhone").HasMaxLength(180).HasColumnType("character varying(180)");
            b.Property<string>("UploadedByName").HasMaxLength(160).HasColumnType("character varying(160)");
            b.HasKey("Id");
            b.HasIndex("EventId", "Status", "CreatedAt");
            b.ToTable("MemoryUploads");
        });

        modelBuilder.Entity("EventMemory.Domain.Entities.GuestWish", b =>
        {
            b.HasOne("EventMemory.Domain.Entities.Event", "Event")
                .WithMany("Wishes")
                .HasForeignKey("EventId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Event");
        });

        modelBuilder.Entity("EventMemory.Domain.Entities.MemoryUpload", b =>
        {
            b.HasOne("EventMemory.Domain.Entities.Event", "Event")
                .WithMany("Uploads")
                .HasForeignKey("EventId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Event");
        });

        modelBuilder.Entity("EventMemory.Domain.Entities.Event", b =>
        {
            b.Navigation("Uploads");
            b.Navigation("Wishes");
        });
    }
}
