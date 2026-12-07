using System.Text.RegularExpressions;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Mappings;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Domain.Interfaces;

namespace OficinaMecanica.Application.Services;

/// <summary>
/// Serviço da entidade PAI (Veículo).
/// Regras de negócio implementadas aqui:
///   RN01 - Não é permitido excluir um veículo que possua ordens de serviço vinculadas.
///   RN02 - O ano do veículo deve estar entre 1950 e o ano atual + 1.
///   RN03 - A placa deve seguir o padrão brasileiro (ABC1234 ou Mercosul ABC1D23) e não pode se repetir.
/// </summary>
public class VeiculoAppService
{
    public const int AnoMinimo = 1950;

    private static readonly Regex PadraoPlaca = new("^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$", RegexOptions.Compiled);

    private readonly IVeiculoRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public VeiculoAppService(IVeiculoRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<VeiculoResponseDto>> ListarAsync()
    {
        var veiculos = await _repository.ObterTodosComOrdensServicoAsync();
        return veiculos.Select(v => v.ParaDto()).ToList();
    }

    public async Task<VeiculoResponseDto?> ObterPorIdAsync(Guid id)
    {
        var veiculo = await _repository.ObterPorIdComOrdensServicoAsync(id);
        return veiculo?.ParaDto();
    }

    public async Task<VeiculoDetalhesDto?> ObterDetalhesAsync(Guid id)
    {
        var veiculo = await _repository.ObterPorIdComOrdensServicoAsync(id);
        return veiculo?.ParaDetalhesDto();
    }

    public async Task<VeiculoResponseDto> CadastrarAsync(CriarVeiculoRequestDto dto)
    {
        var placa = NormalizarPlaca(dto.Placa);
        await ValidarAsync(placa, dto.Modelo, dto.Ano, dto.Proprietario, ignorarVeiculoId: null);

        var veiculo = new Veiculo(placa, dto.Modelo.Trim(), dto.Ano, dto.Proprietario.Trim());

        await _repository.AdicionarAsync(veiculo);
        await _unitOfWork.CommitAsync();

        return veiculo.ParaDto();
    }

    public async Task<VeiculoResponseDto> AtualizarAsync(Guid id, AtualizarVeiculoRequestDto dto)
    {
        var veiculo = await _repository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Veículo não encontrado.");

        var placa = NormalizarPlaca(dto.Placa);
        await ValidarAsync(placa, dto.Modelo, dto.Ano, dto.Proprietario, ignorarVeiculoId: id);

        veiculo.AtualizarDados(placa, dto.Modelo.Trim(), dto.Ano, dto.Proprietario.Trim());

        _repository.Atualizar(veiculo);
        await _unitOfWork.CommitAsync();

        return (await ObterPorIdAsync(id))!;
    }

    public async Task ExcluirAsync(Guid id)
    {
        var veiculo = await _repository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Veículo não encontrado.");

        // RN01 - Impedir exclusão do pai quando existem filhos vinculados
        if (await _repository.PossuiOrdensServicoAsync(id))
        {
            throw new RegraNegocioException(
                "Não é possível excluir este veículo, pois existem ordens de serviço vinculadas a ele. " +
                "Exclua as ordens de serviço primeiro.");
        }

        _repository.Remover(veiculo);
        await _unitOfWork.CommitAsync();
    }

    private async Task ValidarAsync(string placa, string modelo, int ano, string proprietario, Guid? ignorarVeiculoId)
    {
        if (string.IsNullOrWhiteSpace(modelo))
            throw new RegraNegocioException("O modelo do veículo é obrigatório.");

        if (string.IsNullOrWhiteSpace(proprietario))
            throw new RegraNegocioException("O nome do proprietário é obrigatório.");

        // RN02 - Validação de limite numérico do ano
        var anoMaximo = DateTime.Today.Year + 1;
        if (ano < AnoMinimo || ano > anoMaximo)
        {
            throw new RegraNegocioException(
                $"O ano do veículo deve estar entre {AnoMinimo} e {anoMaximo}.");
        }

        // RN03 - Placa válida e única
        if (!PadraoPlaca.IsMatch(placa))
        {
            throw new RegraNegocioException(
                "Placa inválida. Use o padrão antigo (ABC1234) ou o padrão Mercosul (ABC1D23).");
        }

        if (await _repository.ExistePlacaAsync(placa, ignorarVeiculoId))
        {
            throw new RegraNegocioException($"Já existe um veículo cadastrado com a placa {placa}.");
        }
    }

    /// <summary>Remove hífen/espaços e deixa em maiúsculas (ex.: "abc-1d23" vira "ABC1D23").</summary>
    private static string NormalizarPlaca(string? placa)
    {
        return (placa ?? string.Empty)
            .Replace("-", string.Empty)
            .Replace(" ", string.Empty)
            .Trim()
            .ToUpperInvariant();
    }
}
