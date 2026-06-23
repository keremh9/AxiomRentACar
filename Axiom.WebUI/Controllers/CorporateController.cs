using Axiom.DataAccessLayer.Concrete;
using Axiom.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Axiom.WebUI.Controllers
{
    public class CorporateController : Controller
    {
        private readonly Context _context = new Context();

        // Doğrudan Views/Corporate altındaki dosyayı tetikliyoruz
        public IActionResult About()
        {
            return View("~/Views/Corporate/About.cshtml");
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View("~/Views/Corporate/Contact.cshtml");
        }

        [HttpPost]
        public IActionResult Contact(Contact contact)
        {
            contact.Date = DateTime.Now;
            _context.Contacts.Add(contact);
            _context.SaveChanges();
            
            ViewBag.MessageSuccess = "Mesajınız kurumsal departmanımıza başarıyla iletilmiştir. En kısa sürede dönüş sağlanacaktır.";
            return View("~/Views/Corporate/Contact.cshtml");
        }
    }
}