using LojaJogos.Application.Interfaces;
using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LojaJogos.Web.Controllers;

public class CategoriasController : Controller
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _categoriaService.ListarTodosAsync();
        return View(categorias);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categoria categoria)
    {
        try
        {
            await _categoriaService.CriarAsync(categoria);
            TempData["Sucesso"] = "Categoria cadastrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(categoria);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria is null) return NotFound();

        return View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Categoria categoria)
    {
        if (id != categoria.Id) return BadRequest();

        try
        {
            await _categoriaService.AtualizarAsync(categoria);
            TempData["Sucesso"] = "Categoria atualizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(categoria);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria is null) return NotFound();

        return View(categoria);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var removida = await _categoriaService.RemoverAsync(id);
            if (!removida) return NotFound();

            TempData["Sucesso"] = "Categoria excluída com sucesso!";
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}