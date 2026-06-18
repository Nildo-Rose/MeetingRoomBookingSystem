using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Infrastructure.Data.Migrations;

public partial class AddRoomCoordinates : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<double>(
            name: "Latitude",
            table: "MeetingRooms",
            type: "REAL",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<double>(
            name: "Longitude",
            table: "MeetingRooms",
            type: "REAL",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111101"),
            columns: new[] { "Latitude", "Longitude" },
            values: new object[] { -26.10758, 28.05672 });

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111102"),
            columns: new[] { "Latitude", "Longitude" },
            values: new object[] { -26.10764, 28.05668 });

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111103"),
            columns: new[] { "Latitude", "Longitude" },
            values: new object[] { -26.10752, 28.05678 });

        migrationBuilder.UpdateData(
            table: "MeetingRooms",
            keyColumn: "Id",
            keyValue: Guid.Parse("11111111-1111-1111-1111-111111111104"),
            columns: new[] { "Latitude", "Longitude" },
            values: new object[] { -26.10770, 28.05665 });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Latitude", table: "MeetingRooms");
        migrationBuilder.DropColumn(name: "Longitude", table: "MeetingRooms");
    }
}
