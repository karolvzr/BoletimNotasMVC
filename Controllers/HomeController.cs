using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CatalogoProdutosMVC.Models;

namespace CatalogoProdutosMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Boletim()
{
    ViewBag.Disciplinas = new List<string>
    {
        "Matemática",
        "Português",
        "História",
        "Geografia",
        "Inglês"
    };

    ViewBag.Notas = new List<double>
    {
        9.5,
        8.0,
        6.5,
        4.0,
        7.5
    };

    return View();
}

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
