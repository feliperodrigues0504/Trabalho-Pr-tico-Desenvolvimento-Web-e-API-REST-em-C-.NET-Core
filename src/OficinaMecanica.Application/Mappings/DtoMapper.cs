using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Application.Mappings;

/// <summary>Converte entidades do domínio em DTOs de resposta.</summary>
public static class DtoMapper
{
    public static VeiculoResponseDto ParaDto(this Veiculo veiculo) => new()
    {
        Id = veiculo.Id,
        Placa = veiculo.Placa,
        Modelo = veiculo.Modelo,
        Ano = veiculo.Ano,
        Proprietario = veiculo.Proprietario,
        QuantidadeOrdensServico = veiculo.OrdensServico.Count
    };

    public static VeiculoDetalhesDto ParaDetalhesDto(this Veiculo veiculo) => new()
    {
        Id = veiculo.Id,
        Placa = veiculo.Placa,
        Modelo = veiculo.Modelo,
        Ano = veiculo.Ano,
        Proprietario = veiculo.Proprietario,
        QuantidadeOrdensServico = veiculo.OrdensServico.Count,
        OrdensServico = veiculo.OrdensServico
            .OrderByDescending(o => o.DataEntrada)
            .Select(o => o.ParaDto(veiculo))
            .ToList()
    };

    public static OrdemServicoResponseDto ParaDto(this OrdemServico ordem, Veiculo? veiculo = null)
    {
        var dono = veiculo ?? ordem.Veiculo;

        return new OrdemServicoResponseDto
        {
            Id = ordem.Id,
            Descricao = ordem.Descricao,
            DataEntrada = ordem.DataEntrada,
            Valor = ordem.Valor,
            VeiculoId = ordem.VeiculoId,
            VeiculoModelo = dono?.Modelo ?? "Desconhecido",
            VeiculoPlaca = dono?.Placa ?? "-"
        };
    }
}
