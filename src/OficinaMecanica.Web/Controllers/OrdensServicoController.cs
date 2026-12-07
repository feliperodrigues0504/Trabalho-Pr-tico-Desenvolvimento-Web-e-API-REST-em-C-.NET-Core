using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models.ViewModels;

namespace OficinaMecanica.Web.Controllers;

/// <summary>CRUD MVC da entidade FILHA (Ordem de Serviço).</summary>
public class OrdensServicoController : Controller
{
    private readonly OrdemServicoAppService _ordemServicoAppService;
    private readonly VeiculoAppService _veiculoAppService;

    public OrdensServicoController(
        OrdemServicoAppService ordemServicoAppService,
        VeiculoAppService veiculoAppService)
    {
        _ordemServicoAppService = ordemServicoAppService;
        _veiculoAppService = veiculoAppService;
    }

    // GET: /OrdensServico  (lista com o veículo carregado via .Include())
    public async Task<IActionResult> Index()
    {
        var ordens = await _ordemServicoAppService.ListarAsync();
        return View(ordens);
    }

    // GET: /OrdensServico/Cadastrar?veiculoId={id}
    [HttpGet]
    public async Task<IActionResult> Cadastrar(Guid? veiculoId)
    {
        var viewModel = new CadastrarOrdemServicoViewModel
        {
            DataEntrada = DateOnly.FromDateTime(DateTime.Today),
            VeiculoId = veiculoId
        };

        await CarregarVeiculosAsync(veiculoId);
        return View(viewModel);
    }

    // POST: /OrdensServico/Cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarOrdemServicoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarVeiculosAsync(viewModel.VeiculoId);
            return View(viewModel);
        }

        try
        {
            await _ordemServicoAppService.CadastrarAsync(new CriarOrdemServicoRequestDto
            {
                Descricao = viewModel.Descricao,
                DataEntrada = viewModel.DataEntrada,
                Valor = viewModel.Valor!.Value,
                VeiculoId = viewModel.VeiculoId!.Value
            });

            TempData["Sucesso"] = "Ordem de serviço cadastrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarVeiculosAsync(viewModel.VeiculoId);
            return View(viewModel);
        }
    }

    // GET: /OrdensServico/Editar/{id}
    [HttpGet]
    public async Task<IActionResult> Editar(Guid id)
    {
        var ordem = await _ordemServicoAppService.ObterPorIdAsync(id);
        if (ordem == null) return NotFound();

        var viewModel = new EditarOrdemServicoViewModel
        {
            Id = ordem.Id,
            Descricao = ordem.Descricao,
            DataEntrada = ordem.DataEntrada,
            Valor = ordem.Valor,
            VeiculoId = ordem.VeiculoId
        };

        await CarregarVeiculosAsync(ordem.VeiculoId);
        return View(viewModel);
    }

    // POST: /OrdensServico/Editar/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, EditarOrdemServicoViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            await CarregarVeiculosAsync(viewModel.VeiculoId);
            return View(viewModel);
        }

        try
        {
            await _ordemServicoAppService.AtualizarAsync(id, new AtualizarOrdemServicoRequestDto
            {
                Descricao = viewModel.Descricao,
                DataEntrada = viewModel.DataEntrada,
                Valor = viewModel.Valor!.Value,
                VeiculoId = viewModel.VeiculoId!.Value
            });

            TempData["Sucesso"] = "Ordem de serviço atualizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarVeiculosAsync(viewModel.VeiculoId);
            return View(viewModel);
        }
    }

    // GET: /OrdensServico/Excluir/{id}  (página de confirmação)
    [HttpGet]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var ordem = await _ordemServicoAppService.ObterPorIdAsync(id);
        if (ordem == null) return NotFound();

        return View(ordem);
    }

    // POST: /OrdensServico/Excluir/{id}
    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirConfirmado(Guid id)
    {
        try
        {
            await _ordemServicoAppService.ExcluirAsync(id);
            TempData["Sucesso"] = "Ordem de serviço excluída com sucesso!";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Monta o SelectList de veículos usado no &lt;select&gt; dos formulários.</summary>
    private async Task CarregarVeiculosAsync(Guid? veiculoSelecionado)
    {
        var veiculos = await _veiculoAppService.ListarAsync();

        ViewBag.Veiculos = new SelectList(
            veiculos,
            nameof(VeiculoResponseDto.Id),
            nameof(VeiculoResponseDto.Identificacao),
            veiculoSelecionado);
    }
}
