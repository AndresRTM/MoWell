using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoWell.Migrations
{
    /// <inheritdoc />
    public partial class AddHealthLogUserIdDateTimeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HealthLogs_UserId",
                table: "HealthLogs");

            migrationBuilder.CreateIndex(
                name: "HealthLog_UserId_DateTime",
                table: "HealthLogs",
                columns: new[] { "UserId", "DateTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "HealthLog_UserId_DateTime",
                table: "HealthLogs");

            migrationBuilder.CreateIndex(
                name: "IX_HealthLogs_UserId",
                table: "HealthLogs",
                column: "UserId");
        }
    }
}
