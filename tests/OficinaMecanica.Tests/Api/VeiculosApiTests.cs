using System.Net;
using System.Net.Http.Json;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Tests.Apoio;

namespace OficinaMecanica.Tests.Api;

/// <summary>API REST da entidade pai (/api/Veiculos), testada por HTTP com a aplicação inteira no ar.</summary>
public sealed class VeiculosApiTests : IDisposable
{
    private const string Rota = "/api/Veiculos";

    private readonly OficinaWebFactory _fabrica = new();
    private readonly HttpClient _cliente;

    public VeiculosApiTests()
    {
        _cliente = _fabrica.CreateClient();
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    // ---------- GET ----------

    [Fact]
    public async Task Get_lista_os_veiculos_com_a_quantidade_de_ordens()
    {
        var resposta = await _cliente.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var veiculos = await resposta.Content.ReadFromJsonAsync<List<VeiculoResponseDto>>();
        Assert.NotNull(veiculos);
        var porPlaca = veiculos.ToDictionary(v => v.Placa, v => v.QuantidadeOrdensServico);
        Assert.Equal(2, porPlaca["ABC1D23"]);
        Assert.Equal(1, porPlaca["BRA2E19"]);
        Assert.Equal(0, porPlaca["QWE4567"]);
    }

    [Fact]
    public async Task Get_por_id_retorna_200_com_o_veiculo()
    {
        var resposta = await _cliente.GetAsync($"{Rota}/{DadosIniciais.VeiculoGol}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var veiculo = await resposta.Content.ReadFromJsonAsync<VeiculoResponseDto>();
        Assert.NotNull(veiculo);
        Assert.Equal("Volkswagen Gol", veiculo.Modelo);
    }

    [Fact]
    public async Task Get_por_id_inexistente_retorna_404()
    {
        var resposta = await _cliente.GetAsync($"{Rota}/{Guid.NewGuid()}");

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Veículo não encontrado.");
    }

    // ---------- POST ----------

    [Fact]
    public async Task Post_valido_retorna_201_com_a_placa_normalizada()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            placa = "xyz-9a87",
            modelo = "Toyota Corolla",
            ano = 2021,
            proprietario = "Ana Beatriz Rocha"
        });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var criado = await resposta.Content.ReadFromJsonAsync<VeiculoResponseDto>();
        Assert.NotNull(criado);
        Assert.Equal("XYZ9A87", criado.Placa);
        Assert.NotNull(resposta.Headers.Location);
        Assert.EndsWith($"{Rota}/{criado.Id}", resposta.Headers.Location.AbsolutePath, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_com_ano_fora_do_limite_retorna_400_RN02()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            placa = "AAA1111",
            modelo = "Ford Modelo T",
            ano = 1920,
            proprietario = "Teste"
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "entre 1950 e");
    }

    [Fact]
    public async Task Post_com_placa_repetida_retorna_400_RN03()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            placa = "ABC1D23",
            modelo = "Outro carro",
            ano = 2020,
            proprietario = "Teste"
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "Já existe um veículo cadastrado com a placa ABC1D23");
    }

    [Fact]
    public async Task Post_com_placa_fora_do_padrao_retorna_400_RN03()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            placa = "AB12345",
            modelo = "Outro carro",
            ano = 2020,
            proprietario = "Teste"
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "Placa inválida");
    }

    // ---------- PUT ----------

    [Fact]
    public async Task Put_valido_retorna_200_com_os_dados_novos()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{DadosIniciais.VeiculoOnix}", new
        {
            placa = "QWE4567",
            modelo = "Chevrolet Onix Plus",
            ano = 2023,
            proprietario = "João Pedro Alves"
        });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var atualizado = await resposta.Content.ReadFromJsonAsync<VeiculoResponseDto>();
        Assert.NotNull(atualizado);
        Assert.Equal("Chevrolet Onix Plus", atualizado.Modelo);
        Assert.Equal(2023, atualizado.Ano);
    }

    [Fact]
    public async Task Put_em_veiculo_inexistente_retorna_404()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{Guid.NewGuid()}", new
        {
            placa = "XYZ9A87",
            modelo = "Toyota Corolla",
            ano = 2021,
            proprietario = "Ana Beatriz Rocha"
        });

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Veículo não encontrado.");
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task Delete_de_veiculo_com_ordens_retorna_400_RN01_e_o_veiculo_continua()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/{DadosIniciais.VeiculoUno}");

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "ordens de serviço vinculadas");
        var consulta = await _cliente.GetAsync($"{Rota}/{DadosIniciais.VeiculoUno}");
        Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);
    }

    [Fact]
    public async Task Delete_de_veiculo_sem_ordens_retorna_204()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/{DadosIniciais.VeiculoOnix}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
    }

    [Fact]
    public async Task Delete_libera_o_veiculo_depois_que_suas_ordens_sao_excluidas()
    {
        // RN01 na prática: o Gol só tem a OS de freios; sem ela, o veículo pode ser excluído
        var exclusaoDaOrdem = await _cliente.DeleteAsync($"/api/OrdensServico/{DadosIniciais.OrdemFreios}");
        Assert.Equal(HttpStatusCode.NoContent, exclusaoDaOrdem.StatusCode);

        var resposta = await _cliente.DeleteAsync($"{Rota}/{DadosIniciais.VeiculoGol}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
    }

    [Fact]
    public async Task Delete_de_veiculo_inexistente_retorna_404()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/{Guid.NewGuid()}");

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Veículo não encontrado.");
    }
}
