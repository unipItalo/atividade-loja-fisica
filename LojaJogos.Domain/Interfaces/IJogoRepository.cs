using LojaJogos.Domain.Entities;

namespace LojaJogos.Domain.Interfaces;

public interface IJogoRepository
{
    Task<IEnumerable<Jogo>> ObterTodosComCategoriaAsync();
    Task<Jogo?> ObterPorIdComCategoriaAsync(int id);
    Task AdicionarAsync(Jogo jogo);
    Task AtualizarAsync(Jogo jogo);
    Task RemoverAsync(Jogo jogo);
}