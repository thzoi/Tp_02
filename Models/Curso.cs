namespace Academico.Models;

public class Curso
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public string Turno { get; set; } = string.Empty;
    public int CargaHorariaTotal { get; set; }
    public bool Ativo { get; set; } = true;
    public List<Aluno> Alunos { get; set; } = [];
    public List<Disciplina> Disciplinas { get; set; } = [];
}
