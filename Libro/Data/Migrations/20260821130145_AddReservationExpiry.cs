using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Libro.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationExpiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The Reservations table is created by a later migration (AddReservations),
            // which already includes this column. Only add it if the table exists without it.
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[Reservations]', N'U') IS NOT NULL
   AND COL_LENGTH(N'Reservations', N'ReadyExpiresAt') IS NULL
    ALTER TABLE [Reservations] ADD [ReadyExpiresAt] datetime2 NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'Reservations', N'ReadyExpiresAt') IS NOT NULL
    ALTER TABLE [Reservations] DROP COLUMN [ReadyExpiresAt];");
        }
    }
}
