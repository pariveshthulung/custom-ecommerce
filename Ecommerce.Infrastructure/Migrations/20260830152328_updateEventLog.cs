using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateEventLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventLogs_EventTypes_EventTypeId",
                schema: "ecom",
                table: "EventLogs");

            migrationBuilder.DropIndex(
                name: "IX_EventLogs_EventTypeId",
                schema: "ecom",
                table: "EventLogs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EventLogs_EventTypeId",
                schema: "ecom",
                table: "EventLogs",
                column: "EventTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventLogs_EventTypes_EventTypeId",
                schema: "ecom",
                table: "EventLogs",
                column: "EventTypeId",
                principalSchema: "ecom",
                principalTable: "EventTypes",
                principalColumn: "Id");
        }
    }
}
