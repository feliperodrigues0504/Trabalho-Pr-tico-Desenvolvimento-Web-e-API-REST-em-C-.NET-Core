using System.Net;
using System.Net.Http.Json;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Tests.Apoio;

namespace OficinaMecanica.Tests.Api;

/// <summary>
/// API REST da entidade filha (/api/OrdensServico), testada por HTTP com a aplicação inteira no ar.
/// Os corpos das requisições são os mesmos JSON do README e do arquivo .http.
/// </summary>
public sealed class OrdensServicoApiTests : IDisposable
{
    private const string Rota = "/api/OrdensServico";

    private readonly OficinaWebFactory _fabrica = new();
    private readonly HttpClient _cliente;

    public OrdensServicoApiTests()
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
    public async Task Get_lista_as_ordens_com_o_veiculo_de_cada_uma()
    {
        var resposta = await _cliente.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var ordens = await resposta.Content.ReadFromJsonAsync<List<OrdemServicoResponseDto>>();
        Assert.NotNull(ordens);
        Assert.Equal(3, ordens.Count);
        Assert.All(ordens, o => Assert.NotEqual("Desconhecido", o.VeiculoModelo));
    }

    [Fact]
    public async Task Get_por_id_retorna_200_com_a_ordem()
    {
        var resposta = await _cliente.GetAsync($"{Rota}/{DadosIniciais.OrdemTrocaOleo}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var ordem = await resposta.Content.ReadFromJsonAsync<OrdemServicoResponseDto>();
        Assert.NotNull(ordem);
        Assert.Equal("Troca de óleo e filtro de óleo", ordem.Descricao);
        Assert.Equal(180.00m, ordem.Valor);
        Assert.Equal("ABC1D23", ordem.VeiculoPlaca);
    }

    [Fact]
    public async Task Get_por_id_inexistente_retorna_404()
    {
        var resposta = await _cliente.GetAsync($"{Rota}/{Guid.Empty}");

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Ordem de serviço não encontrada.");
    }

    // ---------- POST ----------

    [Fact]
    public async Task Post_valido_retorna_201_com_location_da_nova_ordem()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "Troca das pastilhas de freio dianteiras",
            valor = 350.00m,
            veiculoId = DadosIniciais.VeiculoOnix
        });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var criada = await resposta.Content.ReadFromJsonAsync<OrdemServicoResponseDto>();
        Assert.NotNull(criada);
        Assert.Equal(DadosIniciais.Hoje, criada.DataEntrada); // dataEntrada não enviada
        Assert.Equal("QWE4567", criada.VeiculoPlaca);

        // O header Location aponta para o GET da ordem criada
        Assert.NotNull(resposta.Headers.Location);
        Assert.EndsWith($"{Rota}/{criada.Id}", resposta.Headers.Location.AbsolutePath, StringComparison.OrdinalIgnoreCase);
        var consulta = await _cliente.GetAsync(resposta.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);
    }

    [Fact]
    public async Task Post_com_valor_negativo_retorna_400_RN04()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "Serviço com valor inválido",
            valor = -50.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "maior que zero");
    }

    [Fact]
    public async Task Post_com_data_retroativa_retorna_400_RN05()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "Serviço com data retroativa",
            dataEntrada = "2020-01-01",
            valor = 100.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "não pode ser retroativa");
    }

    [Fact]
    public async Task Post_com_veiculo_inexistente_retorna_400_RN06()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "Serviço para veículo que não existe",
            valor = 100.00m,
            veiculoId = Guid.Empty
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "veículo informado não existe");
    }

    [Fact]
    public async Task Post_sem_descricao_retorna_400_de_validacao()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "",
            valor = 100.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        var mensagens = await RespostasDaApi.AssertErroDeValidacaoAsync(resposta);
        Assert.Contains("A descrição é obrigatória.", mensagens);
    }

    [Fact]
    public async Task Post_com_data_fora_do_formato_iso_retorna_400()
    {
        // A API espera "yyyy-MM-dd"; o formato brasileiro não é aceito no JSON
        var resposta = await _cliente.PostAsJsonAsync(Rota, new
        {
            descricao = "Serviço com data em formato errado",
            dataEntrada = "25/12/2030",
            valor = 100.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        await RespostasDaApi.AssertErroDeValidacaoAsync(resposta);
    }

    // ---------- PUT ----------

    [Fact]
    public async Task Put_valido_retorna_200_com_os_dados_novos()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{DadosIniciais.OrdemTrocaOleo}", new
        {
            descricao = "Troca de óleo, filtro de óleo e filtro de ar",
            dataEntrada = "2026-12-01",
            valor = 230.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var atualizada = await resposta.Content.ReadFromJsonAsync<OrdemServicoResponseDto>();
        Assert.NotNull(atualizada);
        Assert.Equal(230.00m, atualizada.Valor);
        Assert.Equal("Troca de óleo, filtro de óleo e filtro de ar", atualizada.Descricao);
    }

    [Fact]
    public async Task Put_com_valor_zerado_retorna_400_RN04()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{DadosIniciais.OrdemTrocaOleo}", new
        {
            descricao = "Troca de óleo e filtro de óleo",
            valor = 0m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        await RespostasDaApi.AssertRegraVioladaAsync(resposta, "maior que zero");
    }

    [Fact]
    public async Task Put_em_ordem_inexistente_retorna_404()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{Guid.NewGuid()}", new
        {
            descricao = "Ordem que não existe",
            valor = 100.00m,
            veiculoId = DadosIniciais.VeiculoUno
        });

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Ordem de serviço não encontrada.");
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task Delete_retorna_204_e_a_ordem_deixa_de_existir()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/{DadosIniciais.OrdemFreios}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        var consulta = await _cliente.GetAsync($"{Rota}/{DadosIniciais.OrdemFreios}");
        Assert.Equal(HttpStatusCode.NotFound, consulta.StatusCode);
    }

    [Fact]
    public async Task Delete_de_ordem_inexistente_retorna_404()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/{Guid.NewGuid()}");

        await RespostasDaApi.AssertNaoEncontradoAsync(resposta, "Ordem de serviço não encontrada.");
    }
}
