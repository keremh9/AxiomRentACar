namespace Axiom.EntityLayer.Concrete
{
    public class Car
    {
        public int CarId { get; set; }
        public string Brand { get; set; }          // Marka
        public string Model { get; set; }          // Model
        public string VehicleType { get; set; }    // Sedan, SUV, Hatchback
        public int Year { get; set; }               // Üretim Yılı
        public string FuelType { get; set; }       // Benzin, Dizel, Elektrik
        public string TransmissionType { get; set; } // Otomatik, Manuel
        public int Km { get; set; }                 // Kilometre
        public decimal HourlyPrice { get; set; }   // Saatlik Fiyat
        public decimal DailyPrice { get; set; }    // Günlük Fiyat
        public decimal WeeklyPrice { get; set; }   // Haftalık Fiyat
        public decimal MonthlyPrice { get; set; }  // Aylık Fiyat
        public string ImageUrl { get; set; }       // Araç Görseli
        public bool IsAvailable { get; set; }      // Müsaitlik Durumu
    }
}