using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using OficinaMecanica.Tests.Apoio;

namespace OficinaMecanica.Tests.Web;

/// <summary>
/// Interface Web (MVC/Razor) e documentação da API: as telas abrem, os formulários gravam
/// e as regras de negócio aparecem como mensagem na tela.
/// </summary>
public sealed partial class PaginasMvcTests : IDisposable
{
    private const string Uno = "a1b2c3d4-0001-4000-8000-000000000001";
    private const string Onix = "a1b2c3d4-0003-4000-8000-000000000003";
    private const string TrocaOleo = "b1b2c3d4-0001-4000-8000-000000000001";

    private readonly OficinaWebFactory _fabrica = new();
    private readonly HttpClient _cliente;

    public PaginasMvcTests()
    {
        // O cliente guarda cookies (antiforgery e TempData) e segue os redirecionamentos
        _cliente = _fabrica.CreateClient();
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Veiculos")]
    [InlineData("/Veiculos/Cadastrar")]
    [InlineData("/Veiculos/Detalhes/" + Uno)]
    [InlineData("/Veiculos/Editar/" + Uno)]
    [InlineData("/Veiculos/Excluir/" + Onix)]
    [InlineData("/OrdensServico")]
    [InlineData("/OrdensServico/Cadastrar")]
    [InlineData("/OrdensServico/Cadastrar?veiculoId=" + Onix)]
    [InlineData("/OrdensServico/Editar/" + TrocaOleo)]
    [InlineData("/OrdensServico/Excluir/" + TrocaOleo)]
    public async Task Tela_abre_com_sucesso(string endereco)
    {
        var resposta = await _cliente.GetAsync(endereco);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/html", resposta.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/Veiculos/Detalhes/00000000-0000-0000-0000-000000000000")]
    [InlineData("/Veiculos/Editar/00000000-0000-0000-0000-000000000000")]
    [InlineData("/OrdensServico/Editar/00000000-0000-0000-0000-000000000000")]
    [InlineData("/OrdensServico/Excluir/00000000-0000-0000-0000-000000000000")]
    public async Task Registro_inexistente_retorna_404(string endereco)
    {
        var resposta = await _cliente.GetAsync(endereco);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Lista_de_ordens_mostra_modelo_e_placa_do_veiculo()
    {
        var html = await _cliente.GetStringAsync("/OrdensServico");

        Assert.Contains("Troca de óleo e filtro de óleo", html);
        Assert.Contains("Fiat Uno", html);
        Assert.Contains("ABC1D23", html);
    }

    [Fact]
    public async Task Cadastrar_veiculo_pelo_formulario_grava_e_mostra_a_mensagem_de_sucesso()
    {
        var resposta = await EnviarFormularioAsync("/Veiculos/Cadastrar", new()
        {
            ["Placa"] = "XYZ9A87",
            ["Modelo"] = "Toyota Corolla",
            ["Ano"] = "2021",
            ["Proprietario"] = "Ana Beatriz Rocha"
        });

        Assert.Equal("/Veiculos", resposta.RequestMessage?.RequestUri?.AbsolutePath);
        var html = await resposta.Content.ReadAsStringAsync();
        Assert.Contains("Veículo cadastrado com sucesso!", html);
        Assert.Contains("XYZ9A87", html);
    }

    [Fact]
    public async Task Cadastrar_ordem_com_data_retroativa_mostra_o_erro_no_formulario()
    {
        var resposta = await EnviarFormularioAsync("/OrdensServico/Cadastrar", new()
        {
            ["VeiculoId"] = Uno,
            ["Descricao"] = "Serviço com data retroativa",
            ["DataEntrada"] = "2020-01-01",
            ["Valor"] = "100.00"
        });

        // Continua na tela do formulário, com a mensagem da RN05
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("/OrdensServico/Cadastrar", resposta.RequestMessage?.RequestUri?.AbsolutePath);
        Assert.Contains("não pode ser retroativa", await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Excluir_veiculo_com_ordens_pela_tela_mostra_o_aviso_da_RN01()
    {
        var resposta = await EnviarFormularioAsync($"/Veiculos/Excluir/{Uno}", []);

        Assert.Equal("/Veiculos", resposta.RequestMessage?.RequestUri?.AbsolutePath);
        var html = await resposta.Content.ReadAsStringAsync();
        Assert.Contains("Operação não permitida", html);
        Assert.Contains("ordens de serviço vinculadas", html);
    }

    [Fact]
    public async Task Documento_openapi_descreve_as_rotas_da_api()
    {
        var resposta = await _cliente.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        using var documento = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
        var rotas = documento.RootElement.GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();
        Assert.Contains("/api/OrdensServico", rotas);
        Assert.Contains("/api/OrdensServico/{id}", rotas);
        Assert.Contains("/api/Veiculos", rotas);
        Assert.Contains("/api/Veiculos/{id}", rotas);
    }

    [Fact]
    public async Task Swagger_ui_abre()
    {
        var resposta = await _cliente.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    /// <summary>
    /// Abre a tela (GET) para pegar o token antiforgery, como o navegador faz,
    /// e envia o formulário (POST) para o mesmo endereço.
    /// </summary>
    private async Task<HttpResponseMessage> EnviarFormularioAsync(string endereco, Dictionary<string, string> campos)
    {
        var html = await _cliente.GetStringAsync(endereco);
        var token = TokenAntiforgery().Match(html);
        Assert.True(token.Success, $"A tela {endereco} não tem o token antiforgery.");

        campos["__RequestVerificationToken"] = token.Groups[1].Value;
        return await _cliente.PostAsync(endereco, new FormUrlEncodedContent(campos));
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"")]
    private static partial Regex TokenAntiforgery();
}
