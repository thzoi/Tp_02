using Academico.Interfaces;
using Academico.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academico.Controllers;

[Authorize]
public class AlunoController : Controller
{
    private readonly IAlunoRepository _alunoRepository;
    private readonly ICursoRepository _cursoRepository;

    public AlunoController(IAlunoRepository alunoRepository, ICursoRepository cursoRepository)
    {
        _alunoRepository = alunoRepository;
        _cursoRepository = cursoRepository;
    }

    public async Task<IActionResult> Index()
    {
        var alunos = await _alunoRepository.GetAllAlunosAsync();
        return View(alunos);
    }

    public async Task<IActionResult> CriarAluno()
    {
        await CarregarCursosAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("CriarAluno")]
    public async Task<IActionResult> CriarAlunoPostAsync(Aluno aluno)
    {
        if (await _alunoRepository.CriarAlunoAsync(aluno))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = $"Aluno {aluno.Nome} cadastrado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = $"Aluno {aluno.Nome} nao foi cadastrado.";
        }

        return RedirectToAction(nameof(CriarAluno));
    }

    public async Task<IActionResult> AtualizarAluno()
    {
        await CarregarCursosAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("AtualizarAluno")]
    public async Task<IActionResult> AtualizarAlunoPostAsync(Aluno aluno)
    {
        if (await _alunoRepository.AtualizarAlunoAsync(aluno))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = $"Aluno {aluno.Nome} atualizado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = $"Aluno {aluno.Nome} nao foi atualizado.";
        }

        return RedirectToAction(nameof(AtualizarAluno));
    }

    public async Task<IActionResult> ExcluirAluno(int id)
    {
        if (await _alunoRepository.ExcluirAlunoAsync(id))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = "Aluno excluido com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = "Nao foi possivel excluir o aluno.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCursosAsync()
    {
        ViewBag.Cursos = new SelectList(
            await _cursoRepository.GetCursosAtivosAsync(),
            "Id",
            "Nome");
    }
}
