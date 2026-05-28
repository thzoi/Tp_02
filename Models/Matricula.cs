namespace Academico.Models;

public class Matricula
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
    public int TurmaId { get; set; }
    public Turma? Turma { get; set; }
    public DateOnly DataMatricula { get; set; }
    public string Situacao { get; set; } = "Cursando";
    public decimal? NotaFinal { get; set; }
    public int? FrequenciaPercentual { get; set; }
}
