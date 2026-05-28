using Academico.Data;
using Academico.Interfaces;
using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> ObterPorEmailAsync(string email)
    {
        return _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email && x.Ativo);
    }
}
