using System.ComponentModel.DataAnnotations;

namespace OficinaMecanica.Application.DTOs;

public class CriarOrdemServicoRequestDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Opcional. Se não for informada, assume a data de hoje.</summary>
    public DateOnly? DataEntrada { get; set; }

    [Required(ErrorMessage = "O valor é obrigatório.")]
    public decimal Valor { get; set; }

    [Required(ErrorMessage = "O veículo é obrigatório.")]
    public Guid VeiculoId { get; set; }
}

public class AtualizarOrdemServicoRequestDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Opcional. Se não for informada, mantém a data atual da OS.</summary>
    public DateOnly? DataEntrada { get; set; }

    [Required(ErrorMessage = "O valor é obrigatório.")]
    public decimal Valor { get; set; }

    [Required(ErrorMessage = "O veículo é obrigatório.")]
    public Guid VeiculoId { get; set; }
}

public class OrdemServicoResponseDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateOnly DataEntrada { get; set; }
    public decimal Valor { get; set; }
    public Guid VeiculoId { get; set; }
    public string VeiculoModelo { get; set; } = string.Empty;
    public string VeiculoPlaca { get; set; } = string.Empty;
}
