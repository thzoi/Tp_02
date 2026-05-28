using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Academico.Migrations
{
    /// <inheritdoc />
    public partial class DadosAcademicosDemonstracao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Pessoas",
                columns: new[] { "Id", "Cpf", "DataNascimento", "Email", "Nome", "Telefone" },
                values: new object[,]
                {
                    { 1, "777.888.999-00", new DateOnly(1981, 4, 14), "helena.ribeiro@academico.local", "Helena Duarte Ribeiro", "(65) 99811-2200" },
                    { 2, "888.999.000-11", new DateOnly(1978, 8, 30), "marcelo.farias@academico.local", "Marcelo Gomes Farias", "(65) 99822-3300" },
                    { 3, "999.000.111-22", new DateOnly(1987, 12, 5), "patricia.torres@academico.local", "Patricia Almeida Torres", "(65) 99833-4400" },
                    { 4, "111.222.333-44", new DateOnly(2004, 5, 18), "ana.lima@academico.local", "Ana Beatriz Lima", "(65) 99911-2233" },
                    { 5, "222.333.444-55", new DateOnly(2003, 9, 2), "carlos.souza@academico.local", "Carlos Henrique Souza", "(65) 99922-3344" },
                    { 6, "333.444.555-66", new DateOnly(2005, 1, 27), "marina.alves@academico.local", "Marina Costa Alves", "(65) 99933-4455" },
                    { 7, "444.555.666-77", new DateOnly(2006, 7, 12), "joao.martins@academico.local", "Joao Pedro Martins", "(65) 99944-5566" },
                    { 8, "555.666.777-88", new DateOnly(2004, 11, 8), "larissa.rocha@academico.local", "Larissa Fernanda Rocha", "(65) 99955-6677" },
                    { 9, "666.777.888-99", new DateOnly(2002, 3, 21), "rafael.pereira@academico.local", "Rafael Nunes Pereira", "(65) 99966-7788" }
                });

            migrationBuilder.InsertData(
                table: "Alunos",
                columns: new[] { "Id", "CursoId", "Matricula", "SemestreIngresso", "Situacao" },
                values: new object[,]
                {
                    { 4, 1, "20260001", "2026.1", "Ativo" },
                    { 5, 1, "20260002", "2026.1", "Ativo" },
                    { 6, 2, "20260003", "2026.1", "Ativo" },
                    { 7, 3, "20260004", "2026.1", "Ativo" },
                    { 8, 4, "20260005", "2026.1", "Ativo" },
                    { 9, 1, "20250018", "2025.1", "Trancado" }
                });

            migrationBuilder.InsertData(
                table: "Professores",
                columns: new[] { "Id", "Area", "RegimeTrabalho", "Siape", "Titulacao" },
                values: new object[,]
                {
                    { 1, "Computacao", "Dedicacao exclusiva", "SIAPE1001", "Doutorado" },
                    { 2, "Agronomia", "40h", "SIAPE1002", "Mestrado" },
                    { 3, "Redes e Infraestrutura", "40h", "SIAPE1003", "Mestrado" }
                });

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfessorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfessorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfessorId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfessorId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfessorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfessorId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfessorId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfessorId",
                value: 3);

            migrationBuilder.InsertData(
                table: "Matriculas",
                columns: new[] { "Id", "AlunoId", "DataMatricula", "FrequenciaPercentual", "NotaFinal", "Situacao", "TurmaId" },
                values: new object[,]
                {
                    { 1, 4, new DateOnly(2026, 2, 5), null, null, "Cursando", 1 },
                    { 2, 4, new DateOnly(2026, 2, 5), null, null, "Cursando", 2 },
                    { 3, 5, new DateOnly(2026, 2, 6), null, null, "Cursando", 1 },
                    { 4, 6, new DateOnly(2026, 2, 7), null, null, "Cursando", 3 },
                    { 5, 7, new DateOnly(2026, 2, 8), null, null, "Cursando", 4 },
                    { 6, 9, new DateOnly(2025, 8, 10), 72, 6.50m, "Trancada", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Matriculas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Professores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Professores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Professores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Alunos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfessorId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Turmas",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfessorId",
                value: null);
        }
    }
}
