using Academico.Models;

namespace Academico.Interfaces;

public interface IAlunoRepository
{
    Task<bool> CriarAlunoAsync(Aluno aluno);
    Task<List<Aluno>> GetAllAlunosAsync();
    Task<bool> AtualizarAlunoAsync(Aluno aluno);
    Task<bool> ExcluirAlunoAsync(int id);
}
