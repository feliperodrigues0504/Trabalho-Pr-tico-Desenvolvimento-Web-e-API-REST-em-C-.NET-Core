using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.Services;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers;

public class HomeController : Controller
{
    private readonly VeiculoAppService _veiculoAppService;
    private readonly OrdemServicoAppService _ordemServicoAppService;

    public HomeController(
        VeiculoAppService veiculoAppService,
        OrdemServicoAppService ordemServicoAppService)
    {
        _veiculoAppService = veiculoAppService;
        _ordemServicoAppService = ordemServicoAppService;
    }

    public async Task<IActionResult> Index()
    {
        var veiculos = await _veiculoAppService.ListarAsync();
        var ordens = (await _ordemServicoAppService.ListarAsync()).ToList();

        ViewBag.TotalVeiculos = veiculos.Count();
        ViewBag.TotalOrdens = ordens.Count;
        ViewBag.ValorTotal = ordens.Sum(o => o.Valor);

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
