namespace OficinaMecanica.Domain.Exceptions;

/// <summary>
/// Lançada pela camada de serviço quando uma regra de negócio é violada.
/// No MVC vira mensagem de erro na tela; na API vira 400 Bad Request.
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
