using System;

namespace Axiom.EntityLayer.Concrete
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int ReservationId { get; set; } // Hangi rezervasyonun ödemesi
        public string CardHolderName { get; set; } // Kart Sahibi
        public decimal TotalAmount { get; set; }    // Ödenen Tutar
        public DateTime PaymentDate { get; set; }  // Ödeme Tarihi
        public string TransactionStatus { get; set; } // Başarılı, Başarısız
    }
}