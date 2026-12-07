using System.ComponentModel.DataAnnotations;

namespace OficinaMecanica.Application.DTOs;

public class CriarVeiculoRequestDto
{
    [Required(ErrorMessage = "A placa é obrigatória.")]
    [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres.")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    [StringLength(100, ErrorMessage = "O modelo deve ter no máximo 100 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano é obrigatório.")]
    public int Ano { get; set; }

    [Required(ErrorMessage = "O proprietário é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome do proprietário deve ter no máximo 150 caracteres.")]
    public string Proprietario { get; set; } = string.Empty;
}

public class AtualizarVeiculoRequestDto : CriarVeiculoRequestDto
{
}

public class VeiculoResponseDto
{
    public Guid Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string Proprietario { get; set; } = string.Empty;
    public int QuantidadeOrdensServico { get; set; }

    /// <summary>Texto usado para identificar o veículo (ex.: "Fiat Uno - ABC1D23").</summary>
    public string Identificacao => $"{Modelo} - {Placa}";
}

public class VeiculoDetalhesDto : VeiculoResponseDto
{
    public IEnumerable<OrdemServicoResponseDto> OrdensServico { get; set; } = [];
}
