using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Infrastructure.Data.Migrations;

public partial class AddRoomLocation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Location",
            table: "MeetingRooms",
            type: "TEXT",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111101"),
            column: "Location",
            value: "Level 2 · Executive Wing · Sandton Office");

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111102"),
            column: "Location",
            value: "Level 1 · Quiet Zone · North Corridor");

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111103"),
            column: "Location",
            value: "Ground Floor · Innovation Hub · Open Plan");

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111104"),
            column: "Location",
            value: "Level 1 · Wellness Corner · Pod 4");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Location",
            table: "MeetingRooms");
    }
}
