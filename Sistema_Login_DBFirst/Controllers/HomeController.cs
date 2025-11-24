using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sistema_Login_DBFirst.Models;

namespace Sistema_Login_DBFirst.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UsuarioLogado") == null)
        {
            return RedirectToAction("Index", "Login");
        }

        //viewbag = mochilinha que carrega as informacoes para a view
        ViewBag.Usuario = HttpContext.Session.GetString("UsuarioLogado");
        return View();
    }
}
