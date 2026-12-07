using LojaJogos.Domain.Entities;
using LojaJogos.Domain.Interfaces;
using LojaJogos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LojaJogos.Infrastructure.Repositories;

public class JogoRepository : IJogoRepository
{
    private readonly AppDbContext _context;

    public JogoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Jogo>> ObterTodosComCategoriaAsync()
    {
        return await _context.Jogos
            .AsNoTracking()
            .Include(j => j.Categoria)
            .OrderBy(j => j.Nome)
            .ToListAsync();
    }

    public async Task<Jogo?> ObterPorIdComCategoriaAsync(int id)
    {
        return await _context.Jogos
            .Include(j => j.Categoria)
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task AdicionarAsync(Jogo jogo)
    {
        await _context.Jogos.AddAsync(jogo);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Jogo jogo)
    {
        _context.Jogos.Update(jogo);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Jogo jogo)
    {
        _context.Jogos.Remove(jogo);
        await _context.SaveChangesAsync();
    }
}