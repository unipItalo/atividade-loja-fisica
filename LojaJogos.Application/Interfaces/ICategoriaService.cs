using LojaJogos.Domain.Entities;

namespace LojaJogos.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<Categoria>> ListarTodosAsync();
    Task<Categoria?> ObterPorIdAsync(int id);
    Task CriarAsync(Categoria categoria);
    Task AtualizarAsync(Categoria categoria);
    Task<bool> RemoverAsync(int id);
}