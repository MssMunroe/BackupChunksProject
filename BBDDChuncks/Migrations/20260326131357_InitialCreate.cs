using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BBDDChuncks.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chunk",
                columns: table => new
                {
                    HashBruto = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    FileName = table.Column<string>(type: "TEXT", nullable: false),
                    BlobId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Offset = table.Column<long>(type: "INTEGER", nullable: false),
                    StoredSize = table.Column<int>(type: "INTEGER", nullable: false),
                    RefCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chunk", x => x.HashBruto);
                });

            migrationBuilder.CreateTable(
                name: "RestorationPoint",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MachineName = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestorationPoint", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileVersion",
                columns: table => new
                {
                    GuidFile = table.Column<Guid>(type: "TEXT", nullable: false),
                    RestorationPointId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FilePath = table.Column<string>(type: "TEXT", nullable: false),
                    Size = table.Column<long>(type: "INTEGER", nullable: false),
                    FileHash = table.Column<string>(type: "TEXT", nullable: false),
                    EncriptionKey = table.Column<byte[]>(type: "BLOB", nullable: false),
                    isCompressed = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileVersion", x => x.GuidFile);
                    table.ForeignKey(
                        name: "FK_FileVersion_RestorationPoint_RestorationPointId",
                        column: x => x.RestorationPointId,
                        principalTable: "RestorationPoint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FileVersionChunk",
                columns: table => new
                {
                    FileVersionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Ordinal = table.Column<int>(type: "INTEGER", nullable: false),
                    HashId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ChunkHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileVersionChunk", x => new { x.FileVersionId, x.Ordinal });
                    table.ForeignKey(
                        name: "FK_FileVersionChunk_FileVersion_FileVersionId",
                        column: x => x.FileVersionId,
                        principalTable: "FileVersion",
                        principalColumn: "GuidFile",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chunk_HashBruto",
                table: "Chunk",
                column: "HashBruto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileVersion_RestorationPointId",
                table: "FileVersion",
                column: "RestorationPointId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Chunk");

            migrationBuilder.DropTable(
                name: "FileVersionChunk");

            migrationBuilder.DropTable(
                name: "FileVersion");

            migrationBuilder.DropTable(
                name: "RestorationPoint");
        }
    }
}
