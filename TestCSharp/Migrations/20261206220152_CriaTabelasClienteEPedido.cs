using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestCSharp.Migrations
{
    /// <inheritdoc />
    public partial class CriaTabelasClienteEPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_TESTE_CLIENTE",
                columns: table => new
                {
                    ID_CLIENTE = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NM_CLIENTE = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    DS_EMAIL = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    NR_TELEFONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_TESTE_CLIENTE", x => x.ID_CLIENTE);
                });

            migrationBuilder.CreateTable(
                name: "T_TESTE_PEDIDO",
                columns: table => new
                {
                    ID_PEDIDO = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    DT_PEDIDO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    VL_TOTAL = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    ID_CLIENTE = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_TESTE_PEDIDO", x => x.ID_PEDIDO);
                    table.ForeignKey(
                        name: "FK_T_TESTE_PEDIDO_T_TESTE_CLIENTE_ID_CLIENTE",
                        column: x => x.ID_CLIENTE,
                        principalTable: "T_TESTE_CLIENTE",
                        principalColumn: "ID_CLIENTE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_TESTE_PEDIDO_ID_CLIENTE",
                table: "T_TESTE_PEDIDO",
                column: "ID_CLIENTE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_TESTE_PEDIDO");

            migrationBuilder.DropTable(
                name: "T_TESTE_CLIENTE");
        }
    }
}
