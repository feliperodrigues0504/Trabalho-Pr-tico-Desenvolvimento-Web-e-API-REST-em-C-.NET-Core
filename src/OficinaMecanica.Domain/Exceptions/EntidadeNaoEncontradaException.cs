namespace OficinaMecanica.Domain.Exceptions;

/// <summary>
/// Lançada quando o registro procurado não existe.
/// No MVC vira NotFound; na API vira 404 Not Found.
/// </summary>
public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string mensagem) : base(mensagem) { }
}
