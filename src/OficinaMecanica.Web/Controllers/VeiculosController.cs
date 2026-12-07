using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models.ViewModels;

namespace OficinaMecanica.Web.Controllers;

/// <summary>CRUD MVC da entidade PAI (Veículo).</summary>
public class VeiculosController : Controller
{
    private readonly VeiculoAppService _veiculoAppService;

    public VeiculosController(VeiculoAppService veiculoAppService)
    {
        _veiculoAppService = veiculoAppService;
    }

    // GET: /Veiculos
    public async Task<IActionResult> Index()
    {
        var veiculos = await _veiculoAppService.ListarAsync();
        return View(veiculos);
    }

    // GET: /Veiculos/Detalhes/{id}
    public async Task<IActionResult> Detalhes(Guid id)
    {
        var veiculo = await _veiculoAppService.ObterDetalhesAsync(id);
        if (veiculo == null) return NotFound();

        return View(veiculo);
    }

    // GET: /Veiculos/Cadastrar
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View(new CadastrarVeiculoViewModel());
    }

    // POST: /Veiculos/Cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarVeiculoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        try
        {
            await _veiculoAppService.CadastrarAsync(new CriarVeiculoRequestDto
            {
                Placa = viewModel.Placa,
                Modelo = viewModel.Modelo,
                Ano = viewModel.Ano!.Value,
                Proprietario = viewModel.Proprietario
            });

            TempData["Sucesso"] = "Veículo cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    // GET: /Veiculos/Editar/{id}
    [HttpGet]
    public async Task<IActionResult> Editar(Guid id)
    {
        var veiculo = await _veiculoAppService.ObterPorIdAsync(id);
        if (veiculo == null) return NotFound();

        var viewModel = new EditarVeiculoViewModel
        {
            Id = veiculo.Id,
            Placa = veiculo.Placa,
            Modelo = veiculo.Modelo,
            Ano = veiculo.Ano,
            Proprietario = veiculo.Proprietario
        };

        return View(viewModel);
    }

    // POST: /Veiculos/Editar/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, EditarVeiculoViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        try
        {
            await _veiculoAppService.AtualizarAsync(id, new AtualizarVeiculoRequestDto
            {
                Placa = viewModel.Placa,
                Modelo = viewModel.Modelo,
                Ano = viewModel.Ano!.Value,
                Proprietario = viewModel.Proprietario
            });

            TempData["Sucesso"] = "Veículo atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    // GET: /Veiculos/Excluir/{id}  (página de confirmação)
    [HttpGet]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var veiculo = await _veiculoAppService.ObterPorIdAsync(id);
        if (veiculo == null) return NotFound();

        return View(veiculo);
    }

    // POST: /Veiculos/Excluir/{id}
    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirConfirmado(Guid id)
    {
        try
        {
            await _veiculoAppService.ExcluirAsync(id);
            TempData["Sucesso"] = "Veículo excluído com sucesso!";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            // RN01: veículo com ordens de serviço vinculadas
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
