using Microsoft.AspNetCore.Mvc;
using Sistema_Login_DBFirst.Data;
using Sistema_Login_DBFirst.Services;
using Sistema_Login_DBFirst.Models;

namespace Sistema_Login_DBFirst.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrar(string email, string senha)
        {
            //IsNullOrWhiteSpace -verifica se tem espacos em branco ou se esta vazio
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Preencha todos os campos.";
                return View("Index");
            }

            //hash da senha digitada
            byte[] senhaDigitadaHash = HashService.GerarHashBytes(senha);

            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.Email == email);

            if (usuario == null)
            {
                ViewBag.Erro = "E-mail ou senha incorretos.";
                return View("Index");
            }


            //comparar byte a byte da senha

            if (!usuario.SenhaHash.SequenceEqual(senhaDigitadaHash))
            {
                ViewBag.Erro = "E-mail ou senha incorretos:";
                return View("Index");
            }

            //login estiver ok -> salva na sessao
            HttpContext.Session.SetString("UsuarioLogado", usuario.NomeCompleto);
            HttpContext.Session.SetInt32("UsuarioLogadoId", usuario.Id);

            // retorna para a index da home, nao da login
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
