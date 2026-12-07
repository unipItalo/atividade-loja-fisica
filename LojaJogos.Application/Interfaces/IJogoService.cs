using LojaJogos.Domain.Entities;

namespace LojaJogos.Application.Interfaces;

public interface IJogoService
{
    Task<IEnumerable<Jogo>> ListarTodosAsync();
    Task<Jogo?> ObterPorIdAsync(int id);
    Task CriarAsync(Jogo jogo);
    Task AtualizarAsync(Jogo jogo);
    Task<bool> RemoverAsync(int id);
}