using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Infrastructure.Data;
using OficinaMecanica.Infrastructure.Repositories;
using OficinaMecanica.Infrastructure.Utils;
using OficinaMecanica.Tests.Apoio;

namespace OficinaMecanica.Tests.Servicos;

/// <summary>
/// Regras de negócio da entidade filha, na camada Application (OrdemServicoAppService):
///   RN04 - valor maior que zero;
///   RN05 - data de entrada não retroativa;
///   RN06 - a ordem de serviço pertence a um veículo existente.
/// </summary>
public sealed class OrdemServicoAppServiceTests : IDisposable
{
    private readonly BancoDeTeste _banco = new();
    private readonly AppDbContext _contexto;
    private readonly OrdemServicoAppService _servico;

    public OrdemServicoAppServiceTests()
    {
        _contexto = _banco.NovoContexto();
        _servico = new OrdemServicoAppService(
            new OrdemServicoRepository(_contexto),
            new VeiculoRepository(_contexto),
            new UnitOfWork(_contexto));
    }

    public void Dispose()
    {
        _contexto.Dispose();
        _banco.Dispose();
    }

    private static CriarOrdemServicoRequestDto NovaOrdem(
        decimal valor = 350.00m, DateOnly? dataEntrada = null, Guid? veiculoId = null) => new()
    {
        Descricao = "Troca das pastilhas de freio dianteiras",
        DataEntrada = dataEntrada,
        Valor = valor,
        VeiculoId = veiculoId ?? DadosIniciais.VeiculoOnix
    };

    private static AtualizarOrdemServicoRequestDto EdicaoDaTrocaDeOleo(
        decimal valor = 230.00m, DateOnly? dataEntrada = null, Guid? veiculoId = null) => new()
    {
        Descricao = "Troca de óleo, filtro de óleo e filtro de ar",
        DataEntrada = dataEntrada,
        Valor = valor,
        VeiculoId = veiculoId ?? DadosIniciais.VeiculoUno
    };

    // ---------- Cadastro ----------

    [Fact]
    public async Task Cadastrar_grava_a_ordem_ligada_ao_veiculo()
    {
        var criada = await _servico.CadastrarAsync(NovaOrdem());

        Assert.Equal(DadosIniciais.VeiculoOnix, criada.VeiculoId);
        Assert.Equal("Chevrolet Onix", criada.VeiculoModelo);
        Assert.Equal("QWE4567", criada.VeiculoPlaca);
        Assert.Equal(350.00m, criada.Valor);

        using var outroContexto = _banco.NovoContexto();
        Assert.NotNull(await outroContexto.OrdensServico.FindAsync(criada.Id));
    }

    [Fact]
    public async Task Cadastrar_sem_data_de_entrada_usa_a_data_de_hoje()
    {
        var criada = await _servico.CadastrarAsync(NovaOrdem(dataEntrada: null));

        Assert.Equal(DadosIniciais.Hoje, criada.DataEntrada);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Cadastrar_rejeita_descricao_em_branco(string descricao)
    {
        var dto = NovaOrdem();
        dto.Descricao = descricao;

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CadastrarAsync(dto));
    }

    // ---------- RN04: valor maior que zero ----------

    [Theory]
    [InlineData(0)]
    [InlineData(-0.01)]
    [InlineData(-50)]
    public async Task Cadastrar_rejeita_valor_zerado_ou_negativo(double valor)
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovaOrdem(valor: (decimal)valor)));

        Assert.Contains("maior que zero", erro.Message);
    }

    [Fact]
    public async Task Cadastrar_aceita_o_menor_valor_positivo()
    {
        var criada = await _servico.CadastrarAsync(NovaOrdem(valor: 0.01m));

        Assert.Equal(0.01m, criada.Valor);
    }

    // ---------- RN05: data de entrada não retroativa ----------

    [Fact]
    public async Task Cadastrar_rejeita_data_de_entrada_retroativa()
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovaOrdem(dataEntrada: DadosIniciais.Hoje.AddDays(-1))));

        Assert.Contains("não pode ser retroativa", erro.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    public async Task Cadastrar_aceita_data_de_hoje_ou_futura(int diasDepoisDeHoje)
    {
        var data = DadosIniciais.Hoje.AddDays(diasDepoisDeHoje);

        var criada = await _servico.CadastrarAsync(NovaOrdem(dataEntrada: data));

        Assert.Equal(data, criada.DataEntrada);
    }

    // ---------- RN06: veículo existente ----------

    [Fact]
    public async Task Cadastrar_rejeita_veiculo_inexistente()
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovaOrdem(veiculoId: Guid.NewGuid())));

        Assert.Contains("veículo informado não existe", erro.Message);
    }

    [Fact]
    public async Task Cadastrar_rejeita_ordem_sem_veiculo()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovaOrdem(veiculoId: Guid.Empty)));
    }

    // ---------- Atualização ----------

    [Fact]
    public async Task Atualizar_ordem_antiga_sem_mudar_a_data_e_permitido()
    {
        // A troca de óleo dos dados iniciais entrou em 01/12/2026. A RN05 só vale quando a
        // data muda: corrigir a descrição ou o valor de uma OS antiga continua possível.
        var atualizada = await _servico.AtualizarAsync(
            DadosIniciais.OrdemTrocaOleo,
            EdicaoDaTrocaDeOleo(dataEntrada: DadosIniciais.DataEntradaTrocaOleo));

        Assert.Equal(230.00m, atualizada.Valor);
        Assert.Equal("Troca de óleo, filtro de óleo e filtro de ar", atualizada.Descricao);
        Assert.Equal(DadosIniciais.DataEntradaTrocaOleo, atualizada.DataEntrada);
    }

    [Fact]
    public async Task Atualizar_sem_data_mantem_a_data_original()
    {
        var atualizada = await _servico.AtualizarAsync(
            DadosIniciais.OrdemTrocaOleo, EdicaoDaTrocaDeOleo(dataEntrada: null));

        Assert.Equal(DadosIniciais.DataEntradaTrocaOleo, atualizada.DataEntrada);
    }

    [Fact]
    public async Task Atualizar_rejeita_mudar_para_data_retroativa()
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(
                DadosIniciais.OrdemTrocaOleo, EdicaoDaTrocaDeOleo(dataEntrada: new DateOnly(2026, 11, 30))));

        Assert.Contains("não pode ser retroativa", erro.Message);
    }

    [Fact]
    public async Task Atualizar_rejeita_valor_zerado()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(DadosIniciais.OrdemTrocaOleo, EdicaoDaTrocaDeOleo(valor: 0m)));
    }

    [Fact]
    public async Task Atualizar_pode_passar_a_ordem_para_outro_veiculo()
    {
        var atualizada = await _servico.AtualizarAsync(
            DadosIniciais.OrdemTrocaOleo, EdicaoDaTrocaDeOleo(veiculoId: DadosIniciais.VeiculoOnix));

        Assert.Equal(DadosIniciais.VeiculoOnix, atualizada.VeiculoId);
        Assert.Equal("QWE4567", atualizada.VeiculoPlaca);
    }

    [Fact]
    public async Task Atualizar_rejeita_veiculo_inexistente()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(
                DadosIniciais.OrdemTrocaOleo, EdicaoDaTrocaDeOleo(veiculoId: Guid.NewGuid())));
    }

    [Fact]
    public async Task Atualizar_ordem_inexistente_lanca_nao_encontrado()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => _servico.AtualizarAsync(Guid.NewGuid(), EdicaoDaTrocaDeOleo()));
    }

    // ---------- Exclusão e consultas ----------

    [Fact]
    public async Task Excluir_remove_a_ordem()
    {
        await _servico.ExcluirAsync(DadosIniciais.OrdemFreios);

        Assert.Null(await _servico.ObterPorIdAsync(DadosIniciais.OrdemFreios));
    }

    [Fact]
    public async Task Excluir_ordem_inexistente_lanca_nao_encontrado()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => _servico.ExcluirAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task Listar_traz_o_veiculo_de_cada_ordem_da_mais_recente_para_a_mais_antiga()
    {
        var ordens = (await _servico.ListarAsync()).ToList();

        Assert.Equal(
            new[] { DadosIniciais.OrdemFreios, DadosIniciais.OrdemAlinhamento, DadosIniciais.OrdemTrocaOleo },
            ordens.Select(o => o.Id));
        Assert.Equal("BRA2E19", ordens[0].VeiculoPlaca);
        Assert.Equal("Volkswagen Gol", ordens[0].VeiculoModelo);
    }
}
