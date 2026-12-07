using System.ComponentModel.DataAnnotations;

namespace OficinaMecanica.Web.Models.ViewModels;

public class CadastrarOrdemServicoViewModel
{
    [Required(ErrorMessage = "A descrição do serviço é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    [Display(Name = "Descrição do serviço")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de entrada é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de entrada")]
    public DateOnly? DataEntrada { get; set; }

    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Display(Name = "Valor (R$)")]
    public decimal? Valor { get; set; }

    [Required(ErrorMessage = "Selecione o veículo.")]
    [Display(Name = "Veículo")]
    public Guid? VeiculoId { get; set; }
}
