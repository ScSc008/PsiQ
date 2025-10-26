using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PsiQ.Migrations
{
    /// <inheritdoc />
    public partial class attDataHora : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataHora",
                table: "Agendamentos");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Data",
                table: "Agendamentos",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "Hora",
                table: "Agendamentos",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Data",
                table: "Agendamentos");

            migrationBuilder.DropColumn(
                name: "Hora",
                table: "Agendamentos");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataHora",
                table: "Agendamentos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
