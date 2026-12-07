using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;

namespace OficinaMecanica.Web.Controllers.Api;

/// <summary>
/// API REST da entidade PAI (Veículo) — opcional no enunciado.
/// Rota base: /api/Veiculos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VeiculosController : ControllerBase
{
    private readonly VeiculoAppService _veiculoAppService;

    public VeiculosController(VeiculoAppService veiculoAppService)
    {
        _veiculoAppService = veiculoAppService;
    }

    /// <summary>Lista todos os veículos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VeiculoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VeiculoResponseDto>>> ObterTodos()
    {
        var veiculos = await _veiculoAppService.ListarAsync();
        return Ok(veiculos);
    }

    /// <summary>Busca um veículo pelo ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoResponseDto>> ObterPorId(Guid id)
    {
        var veiculo = await _veiculoAppService.ObterPorIdAsync(id);
        if (veiculo == null)
        {
            return NotFound(new { mensagem = "Veículo não encontrado." });
        }

        return Ok(veiculo);
    }

    /// <summary>Cria um novo veículo.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(VeiculoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VeiculoResponseDto>> Criar([FromBody] CriarVeiculoRequestDto request)
    {
        try
        {
            var criado = await _veiculoAppService.CadastrarAsync(request);

            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>Atualiza um veículo existente.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoResponseDto>> Atualizar(Guid id, [FromBody] AtualizarVeiculoRequestDto request)
    {
        try
        {
            var atualizado = await _veiculoAppService.AtualizarAsync(id, request);
            return Ok(atualizado);
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>Remove um veículo (bloqueado se houver ordens de serviço vinculadas).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id)
    {
        try
        {
            await _veiculoAppService.ExcluirAsync(id);
            return NoContent();
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (RegraNegocioException ex)
        {
            // RN01: veículo com ordens de serviço vinculadas
            return BadRequest(new { erro = ex.Message });
        }
    }
}
