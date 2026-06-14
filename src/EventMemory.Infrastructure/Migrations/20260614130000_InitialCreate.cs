using System;
using EventMemory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMemory.Infrastructure.Migrations;

[DbContext(typeof(EventMemoryDbContext))]
[Migration("20260614130000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Events",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                Slug = table.Column<string>(type: "character varying(220)", maxLength: 220, nullable: false),
                HostName = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                Location = table.Column<string>(type: "character varying(220)", maxLength: 220, nullable: false),
                Description = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Events", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GuestWishes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EventId = table.Column<Guid>(type: "uuid", nullable: false),
                GuestName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                Message = table.Column<string>(type: "character varying(1200)", maxLength: 1200, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GuestWishes", x => x.Id);
                table.ForeignKey(
                    name: "FK_GuestWishes_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MemoryUploads",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EventId = table.Column<Guid>(type: "uuid", nullable: false),
                FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                FileUrl = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                FileType = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                UploadedByName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                UploadedByEmailOrPhone = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MemoryUploads", x => x.Id);
                table.ForeignKey(
                    name: "FK_MemoryUploads_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_Events_Slug", table: "Events", column: "Slug", unique: true);
        migrationBuilder.CreateIndex(name: "IX_GuestWishes_EventId_CreatedAt", table: "GuestWishes", columns: new[] { "EventId", "CreatedAt" });
        migrationBuilder.CreateIndex(name: "IX_MemoryUploads_EventId_Status_CreatedAt", table: "MemoryUploads", columns: new[] { "EventId", "Status", "CreatedAt" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "GuestWishes");
        migrationBuilder.DropTable(name: "MemoryUploads");
        migrationBuilder.DropTable(name: "Events");
    }
}
