namespace OficinaMecanica.Domain.Entities;

/// <summary>
/// Entidade PAI do relacionamento 1:N.
/// Um veículo pode possuir várias ordens de serviço.
/// </summary>
public class Veiculo
{
    public Guid Id { get; private set; }
    public string Placa { get; private set; }
    public string Modelo { get; private set; }
    public int Ano { get; private set; }
    public string Proprietario { get; private set; }

    // Navegação 1:N (lado "muitos")
    public IReadOnlyCollection<OrdemServico> OrdensServico => _ordensServico.AsReadOnly();
    private readonly List<OrdemServico> _ordensServico = new();

    public Veiculo(string placa, string modelo, int ano, string proprietario)
    {
        Id = Guid.NewGuid();
        Placa = placa;
        Modelo = modelo;
        Ano = ano;
        Proprietario = proprietario;
    }

    public void AtualizarDados(string placa, string modelo, int ano, string proprietario)
    {
        Placa = placa;
        Modelo = modelo;
        Ano = ano;
        Proprietario = proprietario;
    }
}
