using LojaJogos.Application.Interfaces;
using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Exceptions;
using LojaJogos.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LojaJogos.Web.Controllers.Api;

[ApiController]
[Route("api/jogos")]
public class JogosApiController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogosApiController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    // GET /api/jogos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JogoResponseDto>>> GetAll()
    {
        var jogos = await _jogoService.ListarTodosAsync();
        var resposta = jogos.Select(MapearParaResponse);
        return Ok(resposta);
    }

    // GET /api/jogos/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JogoResponseDto>> GetById(int id)
    {
        var jogo = await _jogoService.ObterPorIdAsync(id);
        if (jogo is null)
            return NotFound(new { erro = "Jogo não encontrado." });

        return Ok(MapearParaResponse(jogo));
    }

    // POST /api/jogos
    [HttpPost]
    public async Task<ActionResult<JogoResponseDto>> Create([FromBody] JogoRequestDto dto)
    {
        try
        {
            var jogo = new Jogo
            {
                Nome = dto.Nome,
                Preco = dto.Preco,
                QuantidadeEstoque = dto.QuantidadeEstoque,
                AnoLancamento = dto.AnoLancamento,
                CategoriaId = dto.CategoriaId
            };

            await _jogoService.CriarAsync(jogo);

            // Recarrega com a Categoria para retornar o CategoriaNome preenchido
            var criado = await _jogoService.ObterPorIdAsync(jogo.Id);
            var resposta = MapearParaResponse(criado ?? jogo);

            return CreatedAtAction(nameof(GetById), new { id = resposta.Id }, resposta);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // PUT /api/jogos/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<JogoResponseDto>> Update(int id, [FromBody] JogoRequestDto dto)
    {
        var existente = await _jogoService.ObterPorIdAsync(id);
        if (existente is null)
            return NotFound(new { erro = "Jogo não encontrado." });

        try
        {
            var jogoAtualizado = new Jogo
            {
                Id = id,
                Nome = dto.Nome,
                Preco = dto.Preco,
                QuantidadeEstoque = dto.QuantidadeEstoque,
                AnoLancamento = dto.AnoLancamento,
                CategoriaId = dto.CategoriaId
            };

            await _jogoService.AtualizarAsync(jogoAtualizado);

            var recarregado = await _jogoService.ObterPorIdAsync(id);
            return Ok(MapearParaResponse(recarregado ?? jogoAtualizado));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // DELETE /api/jogos/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var removido = await _jogoService.RemoverAsync(id);
        if (!removido)
            return NotFound(new { erro = "Jogo não encontrado." });

        return Ok(new { mensagem = "Jogo removido com sucesso." });
    }

    private static JogoResponseDto MapearParaResponse(Jogo jogo)
    {
        return new JogoResponseDto
        {
            Id = jogo.Id,
            Nome = jogo.Nome,
            Preco = jogo.Preco,
            QuantidadeEstoque = jogo.QuantidadeEstoque,
            AnoLancamento = jogo.AnoLancamento,
            CategoriaId = jogo.CategoriaId,
            CategoriaNome = jogo.Categoria?.Nome ?? string.Empty
        };
    }
}