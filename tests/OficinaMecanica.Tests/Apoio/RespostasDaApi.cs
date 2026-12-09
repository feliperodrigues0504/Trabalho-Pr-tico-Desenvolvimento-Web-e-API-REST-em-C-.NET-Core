using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace OficinaMecanica.Tests.Apoio;

/// <summary>Corpo de erro que os controllers da API devolvem: { "erro": ... } ou { "mensagem": ... }.</summary>
public sealed record RespostaDeErro(string? Erro, string? Mensagem);

/// <summary>Conferências repetidas nos testes da API.</summary>
public static class RespostasDaApi
{
    /// <summary>400 Bad Request com { "erro": "..." }, que a API devolve quando uma regra de negócio é violada.</summary>
    public static async Task AssertRegraVioladaAsync(HttpResponseMessage resposta, string trechoDaMensagem)
    {
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<RespostaDeErro>();
        Assert.NotNull(corpo?.Erro);
        Assert.Contains(trechoDaMensagem, corpo.Erro);
    }

    /// <summary>404 Not Found com { "mensagem": "..." }.</summary>
    public static async Task AssertNaoEncontradoAsync(HttpResponseMessage resposta, string mensagem)
    {
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<RespostaDeErro>();
        Assert.Equal(mensagem, corpo?.Mensagem);
    }

    /// <summary>
    /// 400 Bad Request gerado pelo [ApiController] antes de chegar ao serviço
    /// (Data Annotations dos DTOs ou JSON que não pôde ser lido).
    /// </summary>
    public static async Task<IEnumerable<string>> AssertErroDeValidacaoAsync(HttpResponseMessage resposta)
    {
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(corpo);
        Assert.NotEmpty(corpo.Errors);

        return corpo.Errors.Values.SelectMany(mensagens => mensagens);
    }
}
