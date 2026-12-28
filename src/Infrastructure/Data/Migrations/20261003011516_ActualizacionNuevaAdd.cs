using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpaceReservationSystem.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionNuevaAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AlertId",
                table: "Notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_AlertId",
                table: "Notifications",
                column: "AlertId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Alerts_AlertId",
                table: "Notifications",
                column: "AlertId",
                principalTable: "Alerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Alerts_AlertId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_AlertId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "AlertId",
                table: "Notifications");
        }
    }
}
