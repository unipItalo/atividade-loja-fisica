namespace LojaJogos.Domain.Entities;

public class Jogo
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public int AnoLancamento { get; set; }
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}