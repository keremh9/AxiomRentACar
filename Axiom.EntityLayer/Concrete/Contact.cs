using System;

namespace Axiom.EntityLayer.Concrete
{
    public class Contact
    {
        public int ContactId { get; set; }
        public string NameSurname { get; set; } // Gönderen Ad Soyad
        public string Email { get; set; }       // E-Posta
        public string Subject { get; set; }     // Konu
        public string Message { get; set; }     // Mesaj İçeriği
        public DateTime Date { get; set; }       // Gönderim Tarihi
    }
}