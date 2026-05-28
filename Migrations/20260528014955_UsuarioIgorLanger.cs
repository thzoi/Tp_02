using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Academico.Migrations
{
    /// <inheritdoc />
    public partial class UsuarioIgorLanger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Ativo", "Email", "Nome", "PasswordHash", "Perfil" },
                values: new object[] { 2, true, "igorLanger@gmail.com", "Igor Langer", "100000.oXm7fAcQZ1950SmoR+Q66Q==.WHAb9mO+JjHIGrLQiBSYpCEtkFKzyPK5eEgPkQDjRg0=", "Administrador" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
