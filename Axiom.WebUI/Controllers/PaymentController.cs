using Microsoft.AspNetCore.Mvc;
using System;

namespace Axiom.WebUI.Controllers
{
    public class PaymentController : Controller
    {
        // 405 Method Not Allowed hatasını engelleyen kritik post tanımı
        [HttpPost]
        public IActionResult Checkout(int carId, string nameSurname, string phone, string email, DateTime pickUpDate, DateTime dropOffDate, string note)
        {
            // Arayüzdeki Kiralama Özeti panelinin çökmesini engelleyen ViewBag eşleşmeleri
            ViewBag.CarId = carId;
            ViewBag.CarName = "Seçilen Premium Araç";
            ViewBag.ReservationId = 126; // Simüle edilmiş geçici takip ID'si

            // Alış ve teslim tarihi arasındaki gün farkını hesaplayıp dinamik tutar çıkarıyoruz
            int totalDays = (dropOffDate - pickUpDate).Days;
            if (totalDays <= 0) { totalDays = 1; } // Tarih seçilmezse veya hatalıysa 1 gün say

            // Örnek lüks segment günlük tarife çarpanı (Örn: Günlük 5.500 TL)
            ViewBag.TotalAmount = totalDays * 5500;

            // Views/Payment/Checkout.cshtml sayfasını viewbag verileriyle birlikte açar
            return View();
        }

        // Ödeme onaylandıktan sonra başarı sayfasına yönlendiren opsiyonel post metodu
        [HttpPost]
        public IActionResult ProcessPayment(int reservationId, decimal totalAmount, string cardHolderName)
        {
            return RedirectToAction("PaymentSuccess");
        }

        public IActionResult PaymentSuccess()
        {
            return View();
        }
    }
}