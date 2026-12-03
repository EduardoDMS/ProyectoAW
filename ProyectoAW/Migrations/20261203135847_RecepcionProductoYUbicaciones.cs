using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class RecepcionProductoYUbicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecepcionProductoGuia",
                columns: table => new
                {
                    IdRecepcionProductoGuia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdGuia = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioOperador = table.Column<int>(type: "int", nullable: false),
                    CantidadRecibida = table.Column<int>(type: "int", nullable: false),
                    CodigoLeido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EsProductoExtra = table.Column<bool>(type: "bit", nullable: false),
                    MotivoProductoExtra = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Lote = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Serie = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FechaRegistroUtc = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecepcionProductoGuia", x => x.IdRecepcionProductoGuia);
                    table.CheckConstraint("CK_RecepcionProductoGuia_Cantidad", "CantidadRecibida >= 0");
                    table.ForeignKey(
                        name: "FK_RecepcionProductoGuia_Guias_IdGuia",
                        column: x => x.IdGuia,
                        principalTable: "Guias",
                        principalColumn: "IdGuia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecepcionProductoGuia_Productos_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Productos",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecepcionProductoGuia_Usuarios_IdUsuarioOperador",
                        column: x => x.IdUsuarioOperador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UbicacionRecepcionGuia",
                columns: table => new
                {
                    IdUbicacionRecepcionGuia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRecepcionProductoGuia = table.Column<int>(type: "int", nullable: false),
                    IdUbicacionDestino = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UbicacionRecepcionGuia", x => x.IdUbicacionRecepcionGuia);
                    table.CheckConstraint("CK_UbicacionRecepcionGuia_Cantidad", "Cantidad > 0");
                    table.ForeignKey(
                        name: "FK_UbicacionRecepcionGuia_RecepcionProductoGuia_IdRecepcionProductoGuia",
                        column: x => x.IdRecepcionProductoGuia,
                        principalTable: "RecepcionProductoGuia",
                        principalColumn: "IdRecepcionProductoGuia",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UbicacionRecepcionGuia_Ubicaciones_IdUbicacionDestino",
                        column: x => x.IdUbicacionDestino,
                        principalTable: "Ubicaciones",
                        principalColumn: "IdUbicacion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecepcionProductoGuia_IdGuia_FechaRegistroUtc",
                table: "RecepcionProductoGuia",
                columns: new[] { "IdGuia", "FechaRegistroUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_RecepcionProductoGuia_IdGuia_IdProducto",
                table: "RecepcionProductoGuia",
                columns: new[] { "IdGuia", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecepcionProductoGuia_IdProducto",
                table: "RecepcionProductoGuia",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_RecepcionProductoGuia_IdUsuarioOperador",
                table: "RecepcionProductoGuia",
                column: "IdUsuarioOperador");

            migrationBuilder.CreateIndex(
                name: "IX_UbicacionRecepcionGuia_IdRecepcionProductoGuia_IdUbicacionDestino",
                table: "UbicacionRecepcionGuia",
                columns: new[] { "IdRecepcionProductoGuia", "IdUbicacionDestino" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UbicacionRecepcionGuia_IdUbicacionDestino",
                table: "UbicacionRecepcionGuia",
                column: "IdUbicacionDestino");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UbicacionRecepcionGuia");

            migrationBuilder.DropTable(
                name: "RecepcionProductoGuia");
        }
    }
}
