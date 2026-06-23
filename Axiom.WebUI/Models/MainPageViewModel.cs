using Axiom.EntityLayer.Concrete;
using System.Collections.Generic;

namespace Axiom.WebUI.Models
{
    public class MainPageViewModel
    {
        public List<Car> FeaturedCars { get; set; } // Öne Çıkan Araçlar
        public List<string> Campaigns { get; set; } // Kampanyalar (Şimdilik statik liste, ileride Faz 10'da tabloya bağlanacak)
        public string AboutText { get; set; }        // Kurumsal Bilgi
    }
}