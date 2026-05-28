using Academico.Models;
using Academico.Data;
using Academico.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class ProfessorRepository : IProfessorRepository
{
    private readonly AppDbContext _context;

    public ProfessorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CriarProfessorAsync(Professor professor)
    {
        await _context.Professores.AddAsync(professor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Professor>> GetAllProfessoresAsync()
    {
        return await _context.Professores.OrderBy(x => x.Nome).ToListAsync();
    }

    public async Task<bool> AtualizarProfessorAsync(Professor professor)
    {
        var professorBanco = await _context.Professores.FirstOrDefaultAsync(x => x.Id == professor.Id);
        if (professorBanco is null)
        {
            return false;
        }

        professorBanco.Nome = professor.Nome;
        professorBanco.Cpf = professor.Cpf;
        professorBanco.Email = professor.Email;
        professorBanco.Telefone = professor.Telefone;
        professorBanco.Siape = professor.Siape;
        professorBanco.DataNascimento = professor.DataNascimento;
        professorBanco.Area = professor.Area;
        professorBanco.Titulacao = professor.Titulacao;
        professorBanco.RegimeTrabalho = professor.RegimeTrabalho;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExcluirProfessorAsync(int id)
    {
        var linhasAfetadas = await _context.Professores
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        return linhasAfetadas > 0;
    }
}
