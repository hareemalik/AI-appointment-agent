using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointmentAgentAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddGoogleCalendarChoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AddToGoogleCalendar",
                table: "Appointments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddToGoogleCalendar",
                table: "Appointments");
        }
    }
}
