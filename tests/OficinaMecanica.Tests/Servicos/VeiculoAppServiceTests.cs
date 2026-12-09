using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Infrastructure.Data;
using OficinaMecanica.Infrastructure.Repositories;
using OficinaMecanica.Infrastructure.Utils;
using OficinaMecanica.Tests.Apoio;

namespace OficinaMecanica.Tests.Servicos;

/// <summary>
/// Regras de negócio da entidade pai, na camada Application (VeiculoAppService):
///   RN01 - não excluir veículo que tenha ordens de serviço;
///   RN02 - ano entre 1950 e o ano atual + 1;
///   RN03 - placa no padrão antigo (ABC1234) ou Mercosul (ABC1D23), sem repetir.
/// </summary>
public sealed class VeiculoAppServiceTests : IDisposable
{
    private readonly BancoDeTeste _banco = new();
    private readonly AppDbContext _contexto;
    private readonly VeiculoAppService _servico;

    public VeiculoAppServiceTests()
    {
        _contexto = _banco.NovoContexto();
        _servico = new VeiculoAppService(new VeiculoRepository(_contexto), new UnitOfWork(_contexto));
    }

    public void Dispose()
    {
        _contexto.Dispose();
        _banco.Dispose();
    }

    private static CriarVeiculoRequestDto NovoVeiculo(string placa = "XYZ9A87", int ano = 2021) => new()
    {
        Placa = placa,
        Modelo = "Toyota Corolla",
        Ano = ano,
        Proprietario = "Ana Beatriz Rocha"
    };

    private static AtualizarVeiculoRequestDto DadosDoOnix(string placa = "QWE4567") => new()
    {
        Placa = placa,
        Modelo = "Chevrolet Onix Plus",
        Ano = 2023,
        Proprietario = "João Pedro Alves"
    };

    // ---------- Cadastro ----------

    [Fact]
    public async Task Cadastrar_grava_o_veiculo_com_placa_normalizada_e_textos_sem_espacos()
    {
        var dto = NovoVeiculo(placa: "xyz-9a87");
        dto.Modelo = "  Toyota Corolla  ";

        var criado = await _servico.CadastrarAsync(dto);

        Assert.Equal("XYZ9A87", criado.Placa);
        Assert.Equal("Toyota Corolla", criado.Modelo);

        using var outroContexto = _banco.NovoContexto();
        var gravado = await outroContexto.Veiculos.FindAsync(criado.Id);
        Assert.NotNull(gravado);
        Assert.Equal("XYZ9A87", gravado.Placa);
    }

    [Theory]
    [InlineData("", "Ana Beatriz Rocha")]
    [InlineData("Toyota Corolla", "   ")]
    public async Task Cadastrar_rejeita_modelo_ou_proprietario_em_branco(string modelo, string proprietario)
    {
        var dto = NovoVeiculo();
        dto.Modelo = modelo;
        dto.Proprietario = proprietario;

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.CadastrarAsync(dto));
    }

    // ---------- RN02: ano do veículo ----------

    [Theory]
    [InlineData(1949)]
    [InlineData(0)]
    public async Task Cadastrar_rejeita_ano_anterior_a_1950(int ano)
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovoVeiculo(ano: ano)));

        Assert.Contains("entre 1950 e", erro.Message);
    }

    [Fact]
    public async Task Cadastrar_rejeita_ano_depois_do_ano_que_vem()
    {
        var anoInvalido = DateTime.Today.Year + 2;

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovoVeiculo(ano: anoInvalido)));
    }

    [Fact]
    public async Task Cadastrar_aceita_os_anos_limite()
    {
        var maisAntigo = await _servico.CadastrarAsync(NovoVeiculo(placa: "AAA1950", ano: 1950));
        var maisNovo = await _servico.CadastrarAsync(NovoVeiculo(placa: "BBB2A00", ano: DateTime.Today.Year + 1));

        Assert.Equal(1950, maisAntigo.Ano);
        Assert.Equal(DateTime.Today.Year + 1, maisNovo.Ano);
    }

    // ---------- RN03: placa válida e única ----------

    [Theory]
    [InlineData("ABC1234")] // padrão antigo
    [InlineData("DEF1G45")] // padrão Mercosul
    [InlineData("def-1g45")] // minúsculas e hífen são aceitos e normalizados
    public async Task Cadastrar_aceita_placa_no_padrao_antigo_ou_mercosul(string placa)
    {
        var criado = await _servico.CadastrarAsync(NovoVeiculo(placa: placa));

        Assert.Equal(placa.Replace("-", string.Empty).ToUpperInvariant(), criado.Placa);
    }

    [Theory]
    [InlineData("AB12345")] // só duas letras
    [InlineData("ABCD123")] // quatro letras
    [InlineData("ABC12D3")] // letra fora da posição do Mercosul
    [InlineData("ABC123")] // curta demais
    [InlineData("")]
    public async Task Cadastrar_rejeita_placa_fora_do_padrao(string placa)
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovoVeiculo(placa: placa)));

        Assert.Contains("Placa inválida", erro.Message);
    }

    [Fact]
    public async Task Cadastrar_rejeita_placa_ja_cadastrada_mesmo_escrita_de_outro_jeito()
    {
        // "abc-1d23" vira "ABC1D23", a placa do Fiat Uno dos dados iniciais
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CadastrarAsync(NovoVeiculo(placa: "abc-1d23")));

        Assert.Contains("ABC1D23", erro.Message);
    }

    // ---------- Atualização ----------

    [Fact]
    public async Task Atualizar_permite_manter_a_propria_placa()
    {
        var atualizado = await _servico.AtualizarAsync(DadosIniciais.VeiculoOnix, DadosDoOnix());

        Assert.Equal("QWE4567", atualizado.Placa);
        Assert.Equal("Chevrolet Onix Plus", atualizado.Modelo);
        Assert.Equal(2023, atualizado.Ano);
    }

    [Fact]
    public async Task Atualizar_rejeita_placa_de_outro_veiculo()
    {
        // BRA2E19 é a placa do Gol
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(DadosIniciais.VeiculoOnix, DadosDoOnix(placa: "BRA2E19")));

        Assert.Contains("BRA2E19", erro.Message);
    }

    [Fact]
    public async Task Atualizar_aplica_as_regras_do_cadastro()
    {
        var dto = DadosDoOnix();
        dto.Ano = 1920;

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(DadosIniciais.VeiculoOnix, dto));
    }

    [Fact]
    public async Task Atualizar_veiculo_inexistente_lanca_nao_encontrado()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => _servico.AtualizarAsync(Guid.NewGuid(), DadosDoOnix()));
    }

    // ---------- RN01: exclusão ----------

    [Fact]
    public async Task Excluir_rejeita_veiculo_com_ordens_de_servico()
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.ExcluirAsync(DadosIniciais.VeiculoUno));

        Assert.Contains("ordens de serviço vinculadas", erro.Message);

        using var outroContexto = _banco.NovoContexto();
        Assert.NotNull(await outroContexto.Veiculos.FindAsync(DadosIniciais.VeiculoUno));
    }

    [Fact]
    public async Task Excluir_remove_veiculo_sem_ordens_de_servico()
    {
        await _servico.ExcluirAsync(DadosIniciais.VeiculoOnix);

        using var outroContexto = _banco.NovoContexto();
        Assert.Null(await outroContexto.Veiculos.FindAsync(DadosIniciais.VeiculoOnix));
    }

    [Fact]
    public async Task Excluir_veiculo_inexistente_lanca_nao_encontrado()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => _servico.ExcluirAsync(Guid.NewGuid()));
    }

    // ---------- Consultas ----------

    [Fact]
    public async Task Listar_traz_a_quantidade_de_ordens_de_cada_veiculo()
    {
        var veiculos = (await _servico.ListarAsync()).ToDictionary(v => v.Placa);

        Assert.Equal(3, veiculos.Count);
        Assert.Equal(2, veiculos["ABC1D23"].QuantidadeOrdensServico);
        Assert.Equal(1, veiculos["BRA2E19"].QuantidadeOrdensServico);
        Assert.Equal(0, veiculos["QWE4567"].QuantidadeOrdensServico);
    }

    [Fact]
    public async Task Detalhes_trazem_as_ordens_do_veiculo_da_mais_recente_para_a_mais_antiga()
    {
        var detalhes = await _servico.ObterDetalhesAsync(DadosIniciais.VeiculoUno);

        Assert.NotNull(detalhes);
        Assert.Equal(
            new[] { DadosIniciais.OrdemAlinhamento, DadosIniciais.OrdemTrocaOleo },
            detalhes.OrdensServico.Select(o => o.Id));
        Assert.All(detalhes.OrdensServico, o => Assert.Equal("ABC1D23", o.VeiculoPlaca));
    }

    [Fact]
    public async Task Detalhes_de_veiculo_inexistente_retornam_nulo()
    {
        Assert.Null(await _servico.ObterDetalhesAsync(Guid.NewGuid()));
    }
}
