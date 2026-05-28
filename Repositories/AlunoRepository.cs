using Academico.Models;
using Academico.Data;
using Academico.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class AlunoRepository : IAlunoRepository
{
    private readonly AppDbContext _context;

    public AlunoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CriarAlunoAsync(Aluno aluno)
    {
        var totalAlunos = await _context.Alunos.CountAsync();
        aluno.Matricula = $"{DateTime.Now.Year}{totalAlunos + 1:D4}";
        await _context.Alunos.AddAsync(aluno);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Aluno>> GetAllAlunosAsync()
    {
        return await _context.Alunos
            .Include(x => x.Curso)
            .OrderBy(x => x.Nome)
            .ToListAsync();
    }

    public async Task<bool> AtualizarAlunoAsync(Aluno aluno)
    {
        var alunoBanco = await _context.Alunos.FirstOrDefaultAsync(x => x.Id == aluno.Id);
        if (alunoBanco is null)
        {
            return false;
        }

        alunoBanco.Nome = aluno.Nome;
        alunoBanco.Cpf = aluno.Cpf;
        alunoBanco.Email = aluno.Email;
        alunoBanco.Telefone = aluno.Telefone;
        alunoBanco.CursoId = aluno.CursoId;
        alunoBanco.Situacao = aluno.Situacao;
        alunoBanco.SemestreIngresso = aluno.SemestreIngresso;
        alunoBanco.DataNascimento = aluno.DataNascimento;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExcluirAlunoAsync(int id)
    {
        var linhasAfetadas = await _context.Alunos
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        return linhasAfetadas > 0;
    }
}
