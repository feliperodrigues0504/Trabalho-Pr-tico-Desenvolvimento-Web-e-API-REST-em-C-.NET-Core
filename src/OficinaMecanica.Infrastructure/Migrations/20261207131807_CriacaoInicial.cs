using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OficinaMecanica.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "veiculos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    placa = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    modelo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ano = table.Column<int>(type: "integer", nullable: false),
                    proprietario = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veiculos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ordens_servico",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    data_entrada = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    veiculo_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ordens_servico", x => x.id);
                    table.ForeignKey(
                        name: "FK_ordens_servico_veiculos_veiculo_id",
                        column: x => x.veiculo_id,
                        principalTable: "veiculos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "veiculos",
                columns: new[] { "id", "ano", "modelo", "placa", "proprietario" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0001-4000-8000-000000000001"), 2015, "Fiat Uno", "ABC1D23", "Carlos Henrique Silva" },
                    { new Guid("a1b2c3d4-0002-4000-8000-000000000002"), 2019, "Volkswagen Gol", "BRA2E19", "Mariana Souza Lima" },
                    { new Guid("a1b2c3d4-0003-4000-8000-000000000003"), 2022, "Chevrolet Onix", "QWE4567", "João Pedro Alves" }
                });

            migrationBuilder.InsertData(
                table: "ordens_servico",
                columns: new[] { "id", "data_entrada", "descricao", "valor", "veiculo_id" },
                values: new object[,]
                {
                    { new Guid("b1b2c3d4-0001-4000-8000-000000000001"), new DateOnly(2026, 12, 1), "Troca de óleo e filtro de óleo", 180.00m, new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("b1b2c3d4-0002-4000-8000-000000000002"), new DateOnly(2026, 12, 3), "Alinhamento e balanceamento", 150.00m, new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("b1b2c3d4-0003-4000-8000-000000000003"), new DateOnly(2026, 12, 5), "Revisão do sistema de freios (pastilhas e discos)", 420.00m, new Guid("a1b2c3d4-0002-4000-8000-000000000002") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ordens_servico_veiculo_id",
                table: "ordens_servico",
                column: "veiculo_id");

            migrationBuilder.CreateIndex(
                name: "IX_veiculos_placa",
                table: "veiculos",
                column: "placa",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ordens_servico");

            migrationBuilder.DropTable(
                name: "veiculos");
        }
    }
}
