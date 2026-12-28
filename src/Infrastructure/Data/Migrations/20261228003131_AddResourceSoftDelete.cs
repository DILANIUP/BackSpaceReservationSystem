using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpaceReservationSystem.src.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddResourceSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // IF NOT EXISTS: en algunos equipos la columna ya se agregó a mano.
            migrationBuilder.Sql("ALTER TABLE \"Resources\" ADD COLUMN IF NOT EXISTS \"IsDeleted\" boolean NOT NULL DEFAULT FALSE;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Resources");
        }
    }
}
