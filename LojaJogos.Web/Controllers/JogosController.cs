using LojaJogos.Application.Interfaces;
using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LojaJogos.Web.Controllers;

public class JogosController : Controller
{
    private readonly IJogoService _jogoService;
    private readonly ICategoriaService _categoriaService;

    public JogosController(IJogoService jogoService, ICategoriaService categoriaService)
    {
        _jogoService = jogoService;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index()
    {
        var jogos = await _jogoService.ListarTodosAsync();
        return View(jogos);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarCategoriasAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Jogo jogo)
    {
        try
        {
            await _jogoService.CriarAsync(jogo);
            TempData["Sucesso"] = "Jogo cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarCategoriasAsync(jogo.CategoriaId);
            return View(jogo);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var jogo = await _jogoService.ObterPorIdAsync(id);
        if (jogo is null) return NotFound();

        await CarregarCategoriasAsync(jogo.CategoriaId);
        return View(jogo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Jogo jogo)
    {
        if (id != jogo.Id) return BadRequest();

        try
        {
            await _jogoService.AtualizarAsync(jogo);
            TempData["Sucesso"] = "Jogo atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarCategoriasAsync(jogo.CategoriaId);
            return View(jogo);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var jogo = await _jogoService.ObterPorIdAsync(id);
        if (jogo is null) return NotFound();

        return View(jogo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var removido = await _jogoService.RemoverAsync(id);
        if (!removido) return NotFound();

        TempData["Sucesso"] = "Jogo excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCategoriasAsync(int? categoriaSelecionada = null)
    {
        var categorias = await _categoriaService.ListarTodosAsync();
        ViewBag.Categorias = new SelectList(categorias, "Id", "Nome", categoriaSelecionada);
    }
}