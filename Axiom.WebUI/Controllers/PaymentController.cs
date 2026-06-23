using Axiom.DataAccessLayer.Concrete;
using Axiom.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace Axiom.WebUI.Controllers
{
    public class PaymentController : Controller
    {
        private readonly Context _context = new Context();

        // Ödeme Ekranı (Görüntüleme)
        [HttpGet]
        public IActionResult Checkout(int id)
        {
            var reservation = _context.Reservations.FirstOrDefault(x => x.ReservationId == id);
            if (reservation == null) return RedirectToAction("Index", "Home");

            var car = _context.Cars.FirstOrDefault(x => x.CarId == reservation.CarId);
            
            // Basit bir gün hesabı ile toplam tutar hesaplama
            int totalDays = (reservation.DropOffDate - reservation.PickUpDate).Days;
            if (totalDays <= 0) totalDays = 1;

            ViewBag.TotalAmount = totalDays * (car != null ? car.DailyPrice : 2000);
            ViewBag.ReservationId = id;
            ViewBag.CarName = car != null ? $"{car.Brand} {car.Model}" : "Premium Araç";

            return View();
        }

        // Ödeme Yap (Post - Banka Sanal POS Simülasyonu)
        [HttpPost]
        public IActionResult ProcessPayment(int reservationId, string cardHolderName, decimal totalAmount)
        {
            // Gerçekçi bir banka Pos simülasyonu kaydı
            var payment = new Payment
            {
                ReservationId = reservationId,
                CardHolderName = cardHolderName,
                TotalAmount = totalAmount,
                PaymentDate = DateTime.Now,
                TransactionStatus = "Success (Banka Onaylı)"
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            return RedirectToAction("PaymentSuccess");
        }

        public IActionResult PaymentSuccess()
        {
            return View();
        }
    }
}