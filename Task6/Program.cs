using System;
using System.Linq;
using System.Collections.Generic;

namespace Task6
{
    public class Booking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var bookings = new List<Booking>
            {
                new Booking { CustomerName="Rajesh", Destination="Pokhara", Price=12000, DurationInDay=5, IsInternational=false },
                new Booking { CustomerName="Amit", Destination="Kathmandu", Price=8000, DurationInDay=3, IsInternational=false },
                new Booking { CustomerName="Sagar", Destination="Thailand", Price=20000, DurationInDay=6, IsInternational=true },
                new Booking { CustomerName="Aaryan", Destination="India", Price=15000, DurationInDay=7, IsInternational=true },
                new Booking { CustomerName="Pranisha", Destination="Chitwan", Price=11000, DurationInDay=5, IsInternational=false },
            };

           
            var filtered = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)
                .Select(b => new
                {
                    CustomName = $"{b.CustomerName}-{b.Destination}",
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(p => p.Category)  
                .ToList();

           
            Console.WriteLine("Filtered & Projected Tours:");
            foreach (var p in filtered)
            {
                Console.WriteLine(
                    $"Name: {p.CustomName} | Dest: {p.Destination} | Category: {p.Category} | Price: {p.Price:F2}"
                );
            }
        }
    }
}