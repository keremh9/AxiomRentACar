namespace Axiom.EntityLayer.Concrete
{
    public class User
    {
        public int UserId { get; set; }
        public string NameSurname { get; set; } // Ad Soyad
        public string Email { get; set; }       // E-Posta
        public string Password { get; set; }    // Şifre
        public string Role { get; set; }        // Admin veya Member
    }
}