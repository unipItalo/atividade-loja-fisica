namespace LojaJogos.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public int ClassificacaoEtariaMinima { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    public ICollection<Jogo> Jogos { get; set; } = new List<Jogo>();
}