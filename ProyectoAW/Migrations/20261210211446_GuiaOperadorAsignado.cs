using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAW.Migrations
{
    /// <inheritdoc />
    public partial class GuiaOperadorAsignado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioOperador",
                table: "Guias",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Guias_IdUsuarioOperador",
                table: "Guias",
                column: "IdUsuarioOperador");

            migrationBuilder.AddForeignKey(
                name: "FK_Guias_Usuarios_IdUsuarioOperador",
                table: "Guias",
                column: "IdUsuarioOperador",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            // Migra la asignación que antes se almacenaba en IdUsuarioModificacion.
            // Solo las guías en proceso o atendidas fueron tomadas por un operador.
            migrationBuilder.Sql(
                "UPDATE [Guias] SET [IdUsuarioOperador] = [IdUsuarioModificacion] " +
                "WHERE [IdUsuarioModificacion] IS NOT NULL AND [IdEstadoGuia] IN (2, 3);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Guias_Usuarios_IdUsuarioOperador",
                table: "Guias");

            migrationBuilder.DropIndex(
                name: "IX_Guias_IdUsuarioOperador",
                table: "Guias");

            migrationBuilder.DropColumn(
                name: "IdUsuarioOperador",
                table: "Guias");
        }
    }
}
