using Academico.Data;
using Academico.Interfaces;
using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class CursoRepository : ICursoRepository
{
    private readonly AppDbContext _context;

    public CursoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Curso>> GetCursosAtivosAsync()
    {
        return _context.Cursos
            .AsNoTracking()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Nome)
            .ToListAsync();
    }
}
