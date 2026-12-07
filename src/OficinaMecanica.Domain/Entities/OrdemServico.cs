namespace OficinaMecanica.Domain.Entities;

/// <summary>
/// Entidade FILHA do relacionamento 1:N.
/// Cada ordem de serviço pertence a um único veículo.
/// </summary>
public class OrdemServico
{
    public Guid Id { get; private set; }
    public string Descricao { get; private set; }
    public DateOnly DataEntrada { get; private set; }
    public decimal Valor { get; private set; }

    // Chave estrangeira + navegação para a entidade pai
    public Guid VeiculoId { get; private set; }
    public Veiculo? Veiculo { get; private set; }

    public OrdemServico(string descricao, DateOnly dataEntrada, decimal valor, Guid veiculoId)
    {
        Id = Guid.NewGuid();
        Descricao = descricao;
        DataEntrada = dataEntrada;
        Valor = valor;
        VeiculoId = veiculoId;
    }

    public void AtualizarDados(string descricao, DateOnly dataEntrada, decimal valor, Guid veiculoId)
    {
        Descricao = descricao;
        DataEntrada = dataEntrada;
        Valor = valor;
        VeiculoId = veiculoId;
    }
}
