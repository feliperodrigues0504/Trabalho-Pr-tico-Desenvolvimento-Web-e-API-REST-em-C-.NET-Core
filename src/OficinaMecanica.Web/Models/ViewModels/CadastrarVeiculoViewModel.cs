using System.ComponentModel.DataAnnotations;

namespace OficinaMecanica.Web.Models.ViewModels;

public class CadastrarVeiculoViewModel
{
    [Required(ErrorMessage = "A placa é obrigatória.")]
    [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres.")]
    [Display(Name = "Placa")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    [StringLength(100, ErrorMessage = "O modelo deve ter no máximo 100 caracteres.")]
    [Display(Name = "Modelo")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano é obrigatório.")]
    [Display(Name = "Ano de fabricação")]
    public int? Ano { get; set; }

    [Required(ErrorMessage = "O nome do proprietário é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome do proprietário deve ter no máximo 150 caracteres.")]
    [Display(Name = "Proprietário")]
    public string Proprietario { get; set; } = string.Empty;
}
