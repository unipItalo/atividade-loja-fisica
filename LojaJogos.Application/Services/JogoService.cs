using LojaJogos.Application.Interfaces;
using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Exceptions;
using LojaJogos.Domain.Interfaces;

namespace LojaJogos.Application.Services;

public class JogoService : IJogoService
{
    private readonly IJogoRepository _jogoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public JogoService(IJogoRepository jogoRepository, ICategoriaRepository categoriaRepository)
    {
        _jogoRepository = jogoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<Jogo>> ListarTodosAsync()
    {
        return await _jogoRepository.ObterTodosComCategoriaAsync();
    }

    public async Task<Jogo?> ObterPorIdAsync(int id)
    {
        return await _jogoRepository.ObterPorIdComCategoriaAsync(id);
    }

    public async Task CriarAsync(Jogo jogo)
    {
        await ValidarJogoAsync(jogo);
        await _jogoRepository.AdicionarAsync(jogo);
    }

    public async Task AtualizarAsync(Jogo jogo)
    {
        await ValidarJogoAsync(jogo);

        var existente = await _jogoRepository.ObterPorIdComCategoriaAsync(jogo.Id);
        if (existente is null)
            throw new RegraNegocioException("Jogo não encontrado para atualização.");

        existente.Nome = jogo.Nome;
        existente.Preco = jogo.Preco;
        existente.QuantidadeEstoque = jogo.QuantidadeEstoque;
        existente.AnoLancamento = jogo.AnoLancamento;
        existente.CategoriaId = jogo.CategoriaId;

        await _jogoRepository.AtualizarAsync(existente);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var jogo = await _jogoRepository.ObterPorIdComCategoriaAsync(id);
        if (jogo is null)
            return false;

        await _jogoRepository.RemoverAsync(jogo);
        return true;
    }

    private async Task ValidarJogoAsync(Jogo jogo)
    {
        if (string.IsNullOrWhiteSpace(jogo.Nome))
            throw new RegraNegocioException("O nome do jogo é obrigatório.");

        if (jogo.Preco <= 0)
            throw new RegraNegocioException("O preço do jogo deve ser maior que zero.");

        if (jogo.QuantidadeEstoque < 0)
            throw new RegraNegocioException("A quantidade em estoque não pode ser negativa.");

        if (jogo.AnoLancamento < 1900 || jogo.AnoLancamento > DateTime.Now.Year)
            throw new RegraNegocioException($"O ano de lançamento deve estar entre 1900 e {DateTime.Now.Year}.");

        var categoria = await _categoriaRepository.ObterPorIdAsync(jogo.CategoriaId);
        if (categoria is null)
            throw new RegraNegocioException("A categoria informada não existe.");
    }
}