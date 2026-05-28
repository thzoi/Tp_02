using Academico.Models;

namespace Academico.Interfaces;

public interface IProfessorRepository
{
    Task<bool> CriarProfessorAsync(Professor professor);
    Task<List<Professor>> GetAllProfessoresAsync();
    Task<bool> AtualizarProfessorAsync(Professor professor);
    Task<bool> ExcluirProfessorAsync(int id);
}
