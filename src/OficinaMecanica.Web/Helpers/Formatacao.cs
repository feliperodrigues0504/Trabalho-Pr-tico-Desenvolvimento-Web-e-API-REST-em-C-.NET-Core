using System.Globalization;

namespace OficinaMecanica.Web.Helpers;

/// <summary>Formatação brasileira (R$ e dd/MM/yyyy) para exibição nas Views.</summary>
public static class Formatacao
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public static string Moeda(decimal valor) => valor.ToString("C", PtBr);

    public static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", PtBr);
}
