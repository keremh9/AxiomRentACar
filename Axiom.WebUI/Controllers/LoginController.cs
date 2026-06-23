using Axiom.DataAccessLayer.Concrete;
using Axiom.EntityLayer.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Axiom.WebUI.Controllers
{
    public class LoginController : Controller
    {
        private readonly Context _context = new Context();

        // Kayıt Ol Sayfası
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (_context.Users.Any(x => x.Email == user.Email))
            {
                ModelState.AddModelError("", "Bu e-posta adresiyle zaten bir hesap mevcut.");
                return View(user);
            }

            user.Role = "Member"; // Varsayılan rol üye
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("SignIn");
        }

        // Giriş Yap Sayfası
        [HttpGet]
        public IActionResult SignIn() => View();

        [HttpPost]
        public IActionResult SignIn(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email && x.Password == password);
            if (user != null)
            {
                // Oturum verilerini Session'a yazıyoruz
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", user.NameSurname);
                HttpContext.Session.SetString("UserRole", user.Role);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "AdminCar", new { area = "Admin" });
                }
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Hatalı e-posta veya şifre girdiniz.");
            return View();
        }

        // Çıkış Yap
        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}