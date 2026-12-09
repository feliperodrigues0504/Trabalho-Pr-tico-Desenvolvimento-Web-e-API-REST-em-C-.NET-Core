using OficinaMecanica.Infrastructure.Data.Configurations;

namespace OficinaMecanica.Tests.Apoio;

/// <summary>
/// IDs fixos dos dados iniciais da migration (os mesmos do README e do arquivo .http).
/// </summary>
public static class DadosIniciais
{
    /// <summary>Fiat Uno, placa ABC1D23, com 2 ordens de serviço.</summary>
    public static readonly Guid VeiculoUno = VeiculoConfiguration.VeiculoUnoId;

    /// <summary>Volkswagen Gol, placa BRA2E19, com 1 ordem de serviço.</summary>
    public static readonly Guid VeiculoGol = VeiculoConfiguration.VeiculoGolId;

    /// <summary>Chevrolet Onix, placa QWE4567, sem ordens de serviço.</summary>
    public static readonly Guid VeiculoOnix = VeiculoConfiguration.VeiculoOnixId;

    /// <summary>"Troca de óleo e filtro de óleo" do Uno, entrada em 01/12/2026.</summary>
    public static readonly Guid OrdemTrocaOleo = Guid.Parse("b1b2c3d4-0001-4000-8000-000000000001");

    /// <summary>"Alinhamento e balanceamento" do Uno, entrada em 03/12/2026.</summary>
    public static readonly Guid OrdemAlinhamento = Guid.Parse("b1b2c3d4-0002-4000-8000-000000000002");

    /// <summary>"Revisão do sistema de freios" do Gol, entrada em 05/12/2026.</summary>
    public static readonly Guid OrdemFreios = Guid.Parse("b1b2c3d4-0003-4000-8000-000000000003");

    public static readonly DateOnly DataEntradaTrocaOleo = new(2026, 12, 1);

    /// <summary>A mesma "data de hoje" que os serviços usam na RN05.</summary>
    public static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);
}
