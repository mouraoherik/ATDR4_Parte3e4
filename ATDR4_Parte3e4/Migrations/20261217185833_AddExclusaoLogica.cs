using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ATDR4_Parte3e4.Migrations
{
    /// <inheritdoc />
    public partial class AddExclusaoLogica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Reservas",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Reservas");
        }
    }
}
