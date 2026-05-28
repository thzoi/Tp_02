using Academico.Interfaces;
using Academico.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

[Authorize]
public class ProfessorController : Controller
{
    private readonly IProfessorRepository _professorRepository;

    public ProfessorController(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }

    public async Task<IActionResult> Index()
    {
        var professores = await _professorRepository.GetAllProfessoresAsync();
        return View(professores);
    }

    public IActionResult CriarProfessor()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("CriarProfessor")]
    public async Task<IActionResult> CriarProfessorPostAsync(Professor professor)
    {
        if (await _professorRepository.CriarProfessorAsync(professor))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = $"Professor {professor.Nome} cadastrado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = $"Professor {professor.Nome} nao foi cadastrado.";
        }

        return RedirectToAction(nameof(CriarProfessor));
    }

    public IActionResult AtualizarProfessor()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("AtualizarProfessor")]
    public async Task<IActionResult> AtualizarProfessorPostAsync(Professor professor)
    {
        if (await _professorRepository.AtualizarProfessorAsync(professor))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = $"Professor {professor.Nome} atualizado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = $"Professor {professor.Nome} nao foi atualizado.";
        }

        return RedirectToAction(nameof(AtualizarProfessor));
    }

    public async Task<IActionResult> ExcluirProfessor(int id)
    {
        if (await _professorRepository.ExcluirProfessorAsync(id))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] = "Professor excluido com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = "Nao foi possivel excluir o professor.";
        }

        return RedirectToAction(nameof(Index));
    }
}
