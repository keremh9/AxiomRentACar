using System;

namespace Axiom.EntityLayer.Concrete
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public string NameSurname { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime PickUpDate { get; set; }
        public DateTime DropOffDate { get; set; }
        public string? Note { get; set; } // Soru işareti (?) ile boş geçilebilir yapıldı
        
        public int CarId { get; set; }
        public Car Car { get; set; }
    }
}