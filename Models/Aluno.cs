namespace Academico.Models;

public class Aluno : Pessoa
{
    public string Matricula { get; set; } = string.Empty;
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public string Situacao { get; set; } = "Ativo";
    public string SemestreIngresso { get; set; } = string.Empty;
    public List<Disciplina> Disciplinas { get; set; } = [];
    public List<Matricula> Matriculas { get; set; } = [];
}
