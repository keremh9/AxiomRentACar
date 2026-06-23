using Axiom.BusinessLayer.Concrete;
using Axiom.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Axiom.WebUI.Controllers
{
    public class HomeController : Controller
    {
        CarManager cm = new CarManager();

        // Ana Sayfa (Filtreleme Dahil)
        public IActionResult Index(string brand, string vehicleType, string fuelType, string transmissionType, decimal? minPrice, decimal? maxPrice)
        {
            var viewModel = new MainPageViewModel();
            var cars = cm.GetList().Where(x => x.IsAvailable).AsQueryable();

            if (!string.IsNullOrEmpty(brand))
            {
                cars = cars.Where(x => x.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(vehicleType))
            {
                cars = cars.Where(x => x.VehicleType == vehicleType);
            }
            if (!string.IsNullOrEmpty(fuelType))
            {
                cars = cars.Where(x => x.FuelType == fuelType);
            }
            if (!string.IsNullOrEmpty(transmissionType))
            {
                cars = cars.Where(x => x.TransmissionType == transmissionType);
            }
            if (minPrice.HasValue)
            {
                cars = cars.Where(x => x.DailyPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                cars = cars.Where(x => x.DailyPrice <= maxPrice.Value);
            }

            viewModel.FeaturedCars = cars.ToList();

            viewModel.Campaigns = new List<string>
            {
                "Haftalık kiralamalarda %15 Kurumsal indirim fırsatı!",
                "Yeni üyelere özel ilk saatlik kiralamada depozito bizden.",
                "Hafta sonu SUV kiralamalarında kilometre sınırı kaldırıldı!"
            };

            viewModel.AboutText = "AXIOM RENT A CAR, lüks ve konforlu araç filosuyla operasyonel kiralama süreçlerinde premium standartlar sunar.";

            return View(viewModel);
        }

        // Kesin Çözüm: Hakkımızda Sayfası Rota Bağlantısı
        public IActionResult About()
        {
            return View("~/Views/Corporate/About.cshtml");
        }

        // Kesin Çözüm: İletişim Sayfası Rota Bağlantısı
        public IActionResult Contact()
        {
            return View("~/Views/Corporate/Contact.cshtml");
        }
    }
}