using Axiom.DataAccessLayer.Concrete;
using Axiom.EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Axiom.WebUI.Controllers
{
    public class ReservationController : Controller
    {
        private readonly Context _context = new Context();

        [HttpGet]
        public IActionResult CreateReservation(int id)
        {
            var car = _context.Cars.FirstOrDefault(x => x.CarId == id);
            if (car == null) return RedirectToAction("Index", "Home");

            ViewBag.CarInfo = $"{car.Brand} {car.Model} ({car.Year})";
            ViewBag.CarId = id;

            return View();
        }

        [HttpPost]
        public IActionResult CreateReservation(Reservation reservation)
        {
            // SRS Faz 6: Tarih Çakışma Kontrolü (Aynı araç, belirtilen tarih aralığında dolu mu?)
            bool isAlreadyBooked = _context.Reservations.Any(x =>
                x.CarId == reservation.CarId &&
                ((reservation.PickUpDate >= x.PickUpDate && reservation.PickUpDate <= x.DropOffDate) ||
                 (reservation.DropOffDate >= x.PickUpDate && reservation.DropOffDate <= x.DropOffDate) ||
                 (x.PickUpDate >= reservation.PickUpDate && x.PickUpDate <= reservation.DropOffDate))
            );

            if (isAlreadyBooked)
            {
                ModelState.AddModelError("", "Seçtiğiniz tarihler arasında bu araç halihazırda kiralanmıştır. Lütfen farklı tarihler seçiniz.");
                var car = _context.Cars.FirstOrDefault(x => x.CarId == reservation.CarId);
                ViewBag.CarInfo = $"{car.Brand} {car.Model}";
                ViewBag.CarId = reservation.CarId;
                return View(reservation);
            }

            // Rezervasyonu veritabanına kaydediyoruz
            _context.Reservations.Add(reservation);
            _context.SaveChanges();

            // Kaydedilen rezervasyonun ID değerini alıp direkt Sanal POS Ödeme ekranına (Faz 10) yönlendiriyoruz
            return RedirectToAction("Checkout", "Payment", new { id = reservation.ReservationId });
        }

        public IActionResult SuccessPage()
        {
            return View();
        }
    }
}