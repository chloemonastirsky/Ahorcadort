using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ahorcado.Models;

namespace Ahorcado.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Juego.InicializarJuego(usuario,dificultad);
        ViewBag.JugadoresComp=Juego.DevolverListaUsuarios();
        return View();
    }
}
