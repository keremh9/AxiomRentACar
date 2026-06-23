using Axiom.EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Axiom.DataAccessLayer.Concrete
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=AxiomDb.db");
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // Local (images) klasöründen beslenen profesyonel Seed Data
        public void SeedData()
        {
            this.Database.EnsureCreated();

            var existingCars = this.Cars.ToList();
            if (existingCars.Any())
            {
                this.Cars.RemoveRange(existingCars);
                this.SaveChanges();
            }

            var sampleCars = new[]
            {
                // === SEDAN GRUBU ===
                new Car { 
                    Brand = "BMW", Model = "320d M Sport", Year = 2023, Km = 24000, 
                    VehicleType = "Sedan", FuelType = "Dizel", TransmissionType = "Otomatik", 
                    HourlyPrice = 500, DailyPrice = 6200, WeeklyPrice = 38000, MonthlyPrice = 140000, 
                    ImageUrl = "/images/bmw-320d.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Mercedes-Benz", Model = "C200d AMG", Year = 2022, Km = 35000, 
                    VehicleType = "Sedan", FuelType = "Dizel", TransmissionType = "Otomatik", 
                    HourlyPrice = 550, DailyPrice = 6800, WeeklyPrice = 42000, MonthlyPrice = 155000, 
                    ImageUrl = "/images/mercedes-c200.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Audi", Model = "A4 Sedan Executive", Year = 2023, Km = 18000, 
                    VehicleType = "Sedan", FuelType = "Dizel", TransmissionType = "Otomatik", 
                    HourlyPrice = 450, DailyPrice = 5800, WeeklyPrice = 35000, MonthlyPrice = 130000, 
                    ImageUrl = "/images/audi-a4.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Honda", Model = "Civic Executive", Year = 2022, Km = 38000, 
                    VehicleType = "Sedan", FuelType = "Benzin", TransmissionType = "Otomatik", 
                    HourlyPrice = 350, DailyPrice = 4500, WeeklyPrice = 28000, MonthlyPrice = 95000, 
                    ImageUrl = "/images/honda-civic.png", IsAvailable = true 
                },

                // === SUV GRUBU ===
                new Car { 
                    Brand = "Nissan", Model = "Qashqai Designpack", Year = 2023, Km = 15000, 
                    VehicleType = "SUV", FuelType = "Benzin", TransmissionType = "Otomatik", 
                    HourlyPrice = 400, DailyPrice = 5200, WeeklyPrice = 32000, MonthlyPrice = 110000, 
                    ImageUrl = "/images/nissan-qashqai.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Peugeot", Model = "3008 GT Line", Year = 2022, Km = 29000, 
                    VehicleType = "SUV", FuelType = "Benzin", TransmissionType = "Otomatik", 
                    HourlyPrice = 420, DailyPrice = 5500, WeeklyPrice = 34000, MonthlyPrice = 115000, 
                    ImageUrl = "/images/peugeot-3008.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Volkswagen", Model = "Tiguan Elegance", Year = 2023, Km = 12000, 
                    VehicleType = "SUV", FuelType = "Benzin", TransmissionType = "Otomatik", 
                    HourlyPrice = 480, DailyPrice = 6000, WeeklyPrice = 37000, MonthlyPrice = 125000, 
                    ImageUrl = "/images/vw-tiguan.png", IsAvailable = true 
                },

                // === HATCHBACK GRUBU ===
                new Car { 
                    Brand = "Volkswagen", Model = "Golf R-Line", Year = 2022, Km = 22000, 
                    VehicleType = "Hatchback", FuelType = "Benzin", TransmissionType = "Otomatik", 
                    HourlyPrice = 380, DailyPrice = 4800, WeeklyPrice = 29000, MonthlyPrice = 100000, 
                    ImageUrl = "/images/vw-golf.png", IsAvailable = true 
                },
                new Car { 
                    Brand = "Renault", Model = "Clio Touch", Year = 2023, Km = 10000, 
                    VehicleType = "Hatchback", FuelType = "Benzin", TransmissionType = "Manuel", 
                    HourlyPrice = 280, DailyPrice = 3500, WeeklyPrice = 21000, MonthlyPrice = 75000, 
                    ImageUrl = "/images/renault-clio.png", IsAvailable = true 
                }
            };

            this.Cars.AddRange(sampleCars);
            this.SaveChanges();
        }
    }
}