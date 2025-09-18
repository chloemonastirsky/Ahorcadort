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
        Juego juego = new Juego();
        HttpContext.Session.SetString("juego",Objeto.ObjectToString(juego));
        ViewBag.JugadoresComp=juego.DevolverListaUsuarios();
        return View("Index");
    }

    [HttpPost]
    public IActionResult Comenzar(string username, int dificultad){
        Juego juego = Objeto.StringToObject<Juego>(HttpContext.Session.GetString("juego"));
        juego.InicializarJuego(username, dificultad);
        ViewBag.Usuario=username;
        ViewBag.PalabraActual=juego.PalabraActual;
        return View("");
    }

    [HttpPost] 
    public IActionResult FinJuego(int intentos){
        Juego juego = Objeto.StringToObject<Juego>(HttpContext.Session.GetString("juego"));
        juego.FinJuego(intentos);
        return View("Index");

    }
}
