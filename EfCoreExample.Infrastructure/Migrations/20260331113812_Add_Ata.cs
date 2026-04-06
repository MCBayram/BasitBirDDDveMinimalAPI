using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfCoreExample.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Ata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ata",
                table: "shipments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ata",
                table: "shipments");
        }
    }
}
