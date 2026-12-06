using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestCSharp.Migrations
{
    /// <inheritdoc />
    public partial class CriaTabelaCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_TESTE_CATEGORIA",
                columns: table => new
                {
                    ID_CATEGORIA = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NM_CATEGORIA = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    DS_CATEGORIA = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_TESTE_CATEGORIA", x => x.ID_CATEGORIA);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_TESTE_CATEGORIA");
        }
    }
}
