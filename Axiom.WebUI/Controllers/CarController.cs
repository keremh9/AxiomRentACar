using Axiom.BusinessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.WebUI.Controllers
{
    public class CarController : Controller
    {
        CarManager cm = new CarManager();

        // Tüm Araçların Listelendiği Sayfa
        public IActionResult Index()
        {
            var values = cm.GetList();
            return View(values);
        }

        // SRS Faz 5 - Araç Detay Sayfası
        public IActionResult CarDetails(int id)
        {
            var value = cm.GetById(id);
            if (value == null)
            {
                return RedirectToAction("Index");
            }
            return View(value);
        }
    }
}