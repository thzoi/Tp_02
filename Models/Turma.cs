namespace Academico.Models;

public class Turma
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string AnoLetivo { get; set; } = string.Empty;
    public string Semestre { get; set; } = string.Empty;
    public int Vagas { get; set; }
    public int DisciplinaId { get; set; }
    public Disciplina? Disciplina { get; set; }
    public int? ProfessorId { get; set; }
    public Professor? Professor { get; set; }
    public List<Matricula> Matriculas { get; set; } = [];
}
