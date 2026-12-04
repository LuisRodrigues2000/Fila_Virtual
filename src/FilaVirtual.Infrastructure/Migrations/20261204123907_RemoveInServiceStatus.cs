using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilaVirtual.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261204123907_RemoveInServiceStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Tickets_Cpf_Active_Unique",
            table: "Tickets");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_Cpf_Waiting_Unique",
            table: "Tickets",
            column: "Cpf",
            unique: true,
            filter: "[Status] = 'Waiting'");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_Token_Unique",
            table: "Tickets",
            column: "Token",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Tickets_Cpf_Waiting_Unique",
            table: "Tickets");

        migrationBuilder.DropIndex(
            name: "IX_Tickets_Token_Unique",
            table: "Tickets");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_Cpf_Active_Unique",
            table: "Tickets",
            column: "Cpf",
            unique: true,
            filter: "[Status] IN ('Waiting', 'InService')");
    }
}
