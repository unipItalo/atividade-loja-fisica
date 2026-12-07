using LojaJogos.Application.Interfaces;
using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Exceptions;
using LojaJogos.Domain.Interfaces;

namespace LojaJogos.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<Categoria>> ListarTodosAsync()
    {
        return await _categoriaRepository.ObterTodosAsync();
    }

    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        return await _categoriaRepository.ObterPorIdAsync(id);
    }

    public async Task CriarAsync(Categoria categoria)
    {
        ValidarCategoria(categoria);
        categoria.DataCadastro = DateTime.UtcNow;

        await _categoriaRepository.AdicionarAsync(categoria);
    }

    public async Task AtualizarAsync(Categoria categoria)
    {
        ValidarCategoria(categoria);

        var existente = await _categoriaRepository.ObterPorIdAsync(categoria.Id);
        if (existente is null)
            throw new RegraNegocioException("Categoria não encontrada para atualização.");

        existente.Nome = categoria.Nome;
        existente.Descricao = categoria.Descricao;
        existente.ClassificacaoEtariaMinima = categoria.ClassificacaoEtariaMinima;

        await _categoriaRepository.AtualizarAsync(existente);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id);
        if (categoria is null)
            return false;

        var possuiJogos = await _categoriaRepository.PossuiJogosVinculadosAsync(id);
        if (possuiJogos)
            throw new RegraNegocioException("Não é possível excluir esta categoria pois existem jogos vinculados a ela.");

        await _categoriaRepository.RemoverAsync(categoria);
        return true;
    }

    private static void ValidarCategoria(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
            throw new RegraNegocioException("O nome da categoria é obrigatório.");

        if (categoria.ClassificacaoEtariaMinima < 0)
            throw new RegraNegocioException("A classificação etária mínima não pode ser negativa.");
    }
}