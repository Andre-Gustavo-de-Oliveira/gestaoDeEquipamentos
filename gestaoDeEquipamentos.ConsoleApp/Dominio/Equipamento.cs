using gestaoDeEquipamentos.ConsoleApp.Utilidades;

namespace gestaoDeEquipamentos.ConsoleApp.Dominio;


public class Equipamento
{
    public int Id { get; private set; } // propriedade autoimplementada
    public string Nome { get; private set; }
    public decimal PrecoAquisicao { get; private set; }
    public DateTime DataFabricacao { get; private set; }

    // método construtor
    public Equipamento(string nome, decimal precoAquisicao, DateTime dataFabricacao)
    {
        Id = GeradorIds.ObterIdEquipamento();

        Nome = nome;
        PrecoAquisicao = precoAquisicao;
        DataFabricacao = dataFabricacao;
    }

    public void Atualizar(Equipamento equipamentoAtualizado)
    {
        Nome = equipamentoAtualizado.Nome;
        PrecoAquisicao = equipamentoAtualizado.PrecoAquisicao;
        DataFabricacao = equipamentoAtualizado.DataFabricacao;
    }
}