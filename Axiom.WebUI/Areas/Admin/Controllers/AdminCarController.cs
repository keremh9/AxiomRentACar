using Axiom.BusinessLayer.Concrete;
using Axiom.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Axiom.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminCarController : Controller
    {
        CarManager cm = new CarManager();

        // Admin Araç Listesi
        public IActionResult Index()
        {
            var values = cm.GetList();
            return View(values);
        }

        // Yeni Araç Ekleme Sayfası
        [HttpGet]
        public IActionResult AddCar()
        {
            return View();
        }

        // Yeni Araç Ekleme Post İşlemi (Random Görsel Atamalı)
        [HttpPost]
        public IActionResult AddCar(Car car)
        {
            car.IsAvailable = true;

            // Profesyonel, yüksek çözünürlüklü kurumsal araç görselleri havuzu
            var carImages = new List<string>
            {
                "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?auto=format&fit=crop&w=600&q=80", // Sedan Gri
                "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=600&q=80", // Lüks Siyah Sedan
                "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=600&q=80", // SUV Macera
                "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=600&q=80", // Spor Siyah
                "https://images.unsplash.com/photo-1563720223185-11003d516935?auto=format&fit=crop&w=600&q=80", // SUV Kurumsal
                "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=600&q=80"  // BMW Siyah
            };

            // Havuzdan rastgele bir görsel seçiyoruz
            Random rnd = new Random();
            int index = rnd.Next(carImages.Count);
            car.ImageUrl = carImages[index];

            cm.TAdd(car);
            return RedirectToAction("Index", "AdminCar", new { area = "Admin" });
        }

        // Araç Silme İşlemi
        public IActionResult DeleteCar(int id)
        {
            var value = cm.GetById(id);
            if (value != null)
            {
                cm.TDelete(value);
            }
            return RedirectToAction("Index", "AdminCar", new { area = "Admin" });
        }
    }
}