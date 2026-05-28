using Academico.Models;

namespace Academico.Interfaces;

public interface ICursoRepository
{
    Task<List<Curso>> GetCursosAtivosAsync();
}
