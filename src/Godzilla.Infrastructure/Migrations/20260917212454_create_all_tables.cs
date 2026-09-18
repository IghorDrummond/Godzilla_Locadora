using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Godzilla.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class create_all_tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Filmes",
                columns: table => new
                {
                    FilmeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Diretor = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Estoque = table.Column<int>(type: "INTEGER", nullable: false),
                    Excluido = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Filmes", x => x.FilmeId);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    UsuarioId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "BLOB", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "BLOB", nullable: false),
                    Excluido = table.Column<bool>(type: "INTEGER", nullable: false),
                    Perfil = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.UsuarioId);
                });

            migrationBuilder.CreateTable(
                name: "Locacoes",
                columns: table => new
                {
                    LocacaoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FilmeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DataAluguel = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataDevolucao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Excluido = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locacoes", x => x.LocacaoId);
                    table.ForeignKey(
                        name: "FK_Locacoes_Filmes_FilmeId",
                        column: x => x.FilmeId,
                        principalTable: "Filmes",
                        principalColumn: "FilmeId");
                    table.ForeignKey(
                        name: "FK_Locacoes_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId");
                });

            migrationBuilder.InsertData(
                table: "Filmes",
                columns: new[] { "FilmeId", "Diretor", "Estoque", "Excluido", "Titulo" },
                values: new object[,]
                {
                    { new Guid("04a92baa-a2c5-5f24-8f86-847f975e8269"), "Ishiro Honda", 4, false, "King Kong vs. Godzilla" },
                    { new Guid("0f82569f-511f-53d6-91d0-429a59200052"), "Jun Fukuda", 2, false, "Godzilla vs. Megalon" },
                    { new Guid("15b89361-dd3e-5968-9d8b-dd050095a6be"), "Masaaki Tezuka", 2, false, "Godzilla: Tokyo S.O.S." },
                    { new Guid("1acf38e5-d7f3-5a12-92c6-c2f248775453"), "Michael Dougherty", 6, false, "Godzilla: King of the Monsters" },
                    { new Guid("202e12d2-5512-5b9f-b1c0-cee1a95736f4"), "Takao Okawara", 3, false, "Godzilla 2000: Millennium" },
                    { new Guid("2358b281-4c7a-54e3-95e9-f78d673dfcb4"), "Masaaki Tezuka", 2, false, "Godzilla vs. Megaguirus" },
                    { new Guid("2a89fcbe-9e56-58a0-a489-b57b8508c2cf"), "Takao Okawara", 3, false, "Godzilla vs. Mothra" },
                    { new Guid("2b2bc516-f0af-526f-8919-c074768298ed"), "Kazuki Omori", 2, false, "Godzilla vs. Biollante" },
                    { new Guid("37213d48-f0d6-5711-bdc7-be6efc3c279c"), "Jun Fukuda", 4, false, "Godzilla vs. Mechagodzilla" },
                    { new Guid("3ce1be2a-fc19-5015-ae85-1080b0f31fef"), "Motoyoshi Oda", 3, false, "Godzilla Raids Again" },
                    { new Guid("3ea238c5-24ca-5328-b226-8b839627007b"), "Kobun Shizuno", 1, false, "Godzilla: The Planet Eater" },
                    { new Guid("3f46d6d0-7795-560f-ad65-9a9f627a870e"), "Ryuhei Kitamura", 5, false, "Godzilla: Final Wars" },
                    { new Guid("51683579-4bea-5b39-afb8-b015464939d0"), "Kobun Shizuno", 1, false, "Godzilla: Planet of the Monsters" },
                    { new Guid("560fbb1c-8248-508e-9540-ffe99534ea9f"), "Takao Okawara", 4, false, "Godzilla vs. Destoroyah" },
                    { new Guid("5a3bb27f-1858-5858-a432-55c2995c7bf4"), "Jun Fukuda", 1, false, "Son of Godzilla" },
                    { new Guid("6bfb8420-2ef9-5767-9897-8799bf5dc8d1"), "Koji Hashimoto", 3, false, "The Return of Godzilla" },
                    { new Guid("7afbbbbd-59d3-5a0f-ac9b-bb7a6b309c96"), "Masaaki Tezuka", 2, false, "Godzilla Against Mechagodzilla" },
                    { new Guid("814d2108-5d31-5759-b781-6be4b318edde"), "Takashi Yamazaki", 8, false, "Godzilla Minus One" },
                    { new Guid("96a0d20d-5bd4-50af-8127-07610736b478"), "Kazuki Omori", 3, false, "Godzilla vs. King Ghidorah" },
                    { new Guid("aff50c3e-7f37-5526-a82b-6269f94c31e2"), "Adam Wingard", 6, false, "Godzilla x Kong: The New Empire" },
                    { new Guid("b2edf5ce-cc85-5255-b0b4-6b68d103ef4f"), "Kobun Shizuno", 0, false, "Godzilla: City on the Edge of Battle" },
                    { new Guid("c0f6767a-10d5-5b70-bd5b-1c3b1f126fec"), "Ishiro Honda", 0, false, "Godzilla's Revenge" },
                    { new Guid("c4705484-96ce-54c5-9164-a30526cd1ee7"), "Yoshimitsu Banno", 3, false, "Godzilla vs. Hedorah" },
                    { new Guid("c8452a1c-047f-56a0-ae88-2f03a26acce0"), "Ishiro Honda", 5, false, "Godzilla" },
                    { new Guid("cabcc06b-3d6b-5961-ab2a-98c3a3a8cc8c"), "Ishiro Honda", 2, false, "Godzilla vs. Monster Zero" },
                    { new Guid("d6e07e57-4ba3-56a1-af15-a3d993ad67fc"), "Ishiro Honda", 3, false, "Mothra vs. Godzilla" },
                    { new Guid("d73da0a1-0d1e-5ec1-a33b-0bf9b6ba70ca"), "Shusuke Kaneko", 3, false, "Godzilla, Mothra and King Ghidorah" },
                    { new Guid("d786e9a7-1c19-5d3c-884b-8784f213948a"), "Takao Okawara", 2, false, "Godzilla vs. Mechagodzilla II" },
                    { new Guid("d7dc1388-0768-55c2-81e6-afc6491dcfdf"), "Adam Wingard", 7, false, "Godzilla vs. Kong" },
                    { new Guid("dda20910-8bc2-5c2c-9300-4091fa89676a"), "Jun Fukuda", 2, false, "Godzilla vs. the Sea Monster" },
                    { new Guid("e28a649a-5134-5e4c-87f7-ae0cc7686314"), "Kensho Yamashita", 1, false, "Godzilla vs. SpaceGodzilla" },
                    { new Guid("eb707d1f-6779-59f9-8cb0-64963e681ecd"), "Jun Fukuda", 2, false, "Godzilla vs. Gigan" },
                    { new Guid("ef8db504-6fd1-5450-a2b9-7911270004f5"), "Hideaki Anno", 5, false, "Shin Godzilla" },
                    { new Guid("f660e665-4cf9-514a-a3b6-274d5037220b"), "Roland Emmerich", 2, false, "Godzilla" },
                    { new Guid("f9b6f2bc-60c1-5102-8d8f-f1a3bef2eaa3"), "Gareth Edwards", 6, false, "Godzilla" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "UsuarioId", "Email", "Excluido", "Nome", "PasswordHash", "PasswordSalt", "Perfil" },
                values: new object[] { new Guid("016c3fe4-ca26-4ce4-94d4-134c25ff012b"), "admin@godzilla.com", false, "Administrador", new byte[] { 13, 1, 2, 218, 219, 125, 195, 166, 201, 113, 177, 11, 224, 251, 121, 147, 14, 94, 255, 85, 116, 36, 6, 218, 34, 193, 30, 4, 197, 16, 55, 227, 62, 182, 126, 2, 251, 104, 97, 86, 241, 27, 92, 225, 143, 125, 85, 248, 242, 137, 61, 141, 108, 217, 255, 148, 153, 36, 214, 218, 79, 80, 14, 68 }, new byte[] { 240, 221, 114, 193, 56, 201, 17, 157, 91, 36, 164, 228, 104, 43, 253, 221, 41, 5, 144, 132, 98, 53, 222, 156, 105, 207, 139, 191, 172, 199, 171, 248, 5, 47, 172, 139, 0, 244, 200, 103, 93, 31, 45, 65, 32, 146, 160, 195, 40, 45, 28, 109, 96, 116, 95, 251, 181, 190, 237, 255, 79, 226, 16, 138, 1, 142, 119, 182, 176, 175, 217, 104, 220, 44, 74, 133, 206, 24, 123, 178, 230, 9, 155, 7, 253, 117, 89, 91, 24, 152, 228, 243, 162, 189, 232, 46, 15, 28, 150, 166, 45, 87, 158, 149, 239, 100, 161, 233, 105, 93, 184, 77, 29, 189, 46, 79, 122, 193, 57, 191, 250, 96, 91, 87, 64, 182, 216, 57 }, "Admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Locacoes_FilmeId",
                table: "Locacoes",
                column: "FilmeId");

            migrationBuilder.CreateIndex(
                name: "IX_Locacoes_UsuarioId",
                table: "Locacoes",
                column: "UsuarioId",
                unique: true,
                filter: "\"DataDevolucao\" IS NULL AND \"Excluido\" = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true,
                filter: "\"Excluido\" = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Locacoes");

            migrationBuilder.DropTable(
                name: "Filmes");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
