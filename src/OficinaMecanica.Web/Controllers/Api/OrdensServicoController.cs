using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;

namespace OficinaMecanica.Web.Controllers.Api;

/// <summary>
/// API REST da entidade FILHA (Ordem de Serviço).
/// Rota base: /api/OrdensServico
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdensServicoController : ControllerBase
{
    private readonly OrdemServicoAppService _ordemServicoAppService;

    public OrdensServicoController(OrdemServicoAppService ordemServicoAppService)
    {
        _ordemServicoAppService = ordemServicoAppService;
    }

    /// <summary>Lista todas as ordens de serviço.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrdemServicoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponseDto>>> ObterTodas()
    {
        var ordens = await _ordemServicoAppService.ListarAsync();
        return Ok(ordens);
    }

    /// <summary>Busca uma ordem de serviço pelo ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrdemServicoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdemServicoResponseDto>> ObterPorId(Guid id)
    {
        var ordem = await _ordemServicoAppService.ObterPorIdAsync(id);
        if (ordem == null)
        {
            return NotFound(new { mensagem = "Ordem de serviço não encontrada." });
        }

        return Ok(ordem);
    }

    /// <summary>Cria uma nova ordem de serviço.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrdemServicoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrdemServicoResponseDto>> Criar([FromBody] CriarOrdemServicoRequestDto request)
    {
        try
        {
            var criada = await _ordemServicoAppService.CadastrarAsync(request);

            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>Atualiza uma ordem de serviço existente.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrdemServicoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdemServicoResponseDto>> Atualizar(Guid id, [FromBody] AtualizarOrdemServicoRequestDto request)
    {
        try
        {
            var atualizada = await _ordemServicoAppService.AtualizarAsync(id, request);
            return Ok(atualizada);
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

    /// <summary>Remove uma ordem de serviço existente.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id)
    {
        try
        {
            await _ordemServicoAppService.ExcluirAsync(id);
            return NoContent();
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
}
