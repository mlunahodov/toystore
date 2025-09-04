using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToyStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TDS_TB_Brinquedos",
                columns: table => new
                {
                    Id_brinquedo = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome_brinquedo = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Tipo_brinquedo = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Classificacao = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    Tamanho = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TDS_TB_Brinquedos", x => x.Id_brinquedo);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TDS_TB_Brinquedos");
        }
    }
}
