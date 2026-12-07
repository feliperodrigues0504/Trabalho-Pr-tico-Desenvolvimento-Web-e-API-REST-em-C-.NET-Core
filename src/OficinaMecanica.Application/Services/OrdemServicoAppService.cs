using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Mappings;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Domain.Interfaces;

namespace OficinaMecanica.Application.Services;

/// <summary>
/// Serviço da entidade FILHA (Ordem de Serviço).
/// Regras de negócio implementadas aqui:
///   RN04 - O valor da ordem de serviço deve ser maior que zero (não aceita valor negativo ou zerado).
///   RN05 - A data de entrada não pode ser retroativa (anterior à data de hoje).
///   RN06 - A ordem de serviço deve estar vinculada a um veículo existente.
/// </summary>
public class OrdemServicoAppService
{
    private readonly IOrdemServicoRepository _repository;
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrdemServicoAppService(
        IOrdemServicoRepository repository,
        IVeiculoRepository veiculoRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _veiculoRepository = veiculoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<OrdemServicoResponseDto>> ListarAsync()
    {
        var ordens = await _repository.ObterTodasComVeiculoAsync();
        return ordens.Select(o => o.ParaDto()).ToList();
    }

    public async Task<OrdemServicoResponseDto?> ObterPorIdAsync(Guid id)
    {
        var ordem = await _repository.ObterPorIdComVeiculoAsync(id);
        return ordem?.ParaDto();
    }

    public async Task<OrdemServicoResponseDto> CadastrarAsync(CriarOrdemServicoRequestDto dto)
    {
        var dataEntrada = dto.DataEntrada ?? Hoje;

        ValidarDescricao(dto.Descricao);
        ValidarValor(dto.Valor);
        ValidarDataNaoRetroativa(dataEntrada);
        await ValidarVeiculoExistenteAsync(dto.VeiculoId);

        var ordem = new OrdemServico(dto.Descricao.Trim(), dataEntrada, dto.Valor, dto.VeiculoId);

        await _repository.AdicionarAsync(ordem);
        await _unitOfWork.CommitAsync();

        return (await ObterPorIdAsync(ordem.Id))!;
    }

    public async Task<OrdemServicoResponseDto> AtualizarAsync(Guid id, AtualizarOrdemServicoRequestDto dto)
    {
        var ordem = await _repository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Ordem de serviço não encontrada.");

        var novaData = dto.DataEntrada ?? ordem.DataEntrada;

        ValidarDescricao(dto.Descricao);
        ValidarValor(dto.Valor);

        // RN05 na edição: só valida se a data foi alterada
        // (uma OS antiga pode ser editada sem precisar mudar a data original)
        if (novaData != ordem.DataEntrada)
        {
            ValidarDataNaoRetroativa(novaData);
        }

        await ValidarVeiculoExistenteAsync(dto.VeiculoId);

        ordem.AtualizarDados(dto.Descricao.Trim(), novaData, dto.Valor, dto.VeiculoId);

        _repository.Atualizar(ordem);
        await _unitOfWork.CommitAsync();

        return (await ObterPorIdAsync(id))!;
    }

    public async Task ExcluirAsync(Guid id)
    {
        var ordem = await _repository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Ordem de serviço não encontrada.");

        _repository.Remover(ordem);
        await _unitOfWork.CommitAsync();
    }

    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    private static void ValidarDescricao(string? descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new RegraNegocioException("A descrição do serviço é obrigatória.");
    }

    // RN04 - Não permitir valor negativo ou zerado
    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException("O valor da ordem de serviço deve ser maior que zero.");
    }

    // RN05 - Impedir cadastro com data retroativa
    private static void ValidarDataNaoRetroativa(DateOnly data)
    {
        if (data < Hoje)
        {
            throw new RegraNegocioException(
                $"A data de entrada não pode ser retroativa. Informe uma data a partir de {Hoje:dd/MM/yyyy}.");
        }
    }

    // RN06 - A OS precisa pertencer a um veículo existente
    private async Task ValidarVeiculoExistenteAsync(Guid veiculoId)
    {
        if (veiculoId == Guid.Empty || await _veiculoRepository.ObterPorIdAsync(veiculoId) is null)
            throw new RegraNegocioException("O veículo informado não existe.");
    }
}
