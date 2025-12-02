using System;
using System.Collections.Generic;
using System.Linq;

namespace Task5
{
    class CashierSales
    {
        public string Name { get; set; }
        public double Sales { get; set; }
    }

    class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Song
    {
        public string Title { get; set; }
        public int DurationInSeconds { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
          
            var cashierSales = new List<CashierSales>
            {
                new CashierSales { Name="C1", Sales=1200 },
                new CashierSales { Name="C2", Sales=800 },
                new CashierSales { Name="C3", Sales=2200 }
            };

            int totalCashiers = cashierSales.Count();
            double totalSales = cashierSales.Sum(c => c.Sales);
            double maxSales = cashierSales.Max(c => c.Sales);
            double minSales = cashierSales.Min(c => c.Sales);
            double avgSales = cashierSales.Average(c => c.Sales);

            Console.WriteLine($"Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: {totalSales}");
            Console.WriteLine($"Highest: {maxSales}, Lowest: {minSales}, Avg: {avgSales:F2}");

            // -----------------------------
            // Quantifier Operators (Any/All)
            // -----------------------------
            var applicants = new List<Applicant>
            {
                new Applicant { Name="A", Age=20 },
                new Applicant { Name="B", Age=17 },
                new Applicant { Name="C", Age=19 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Any under 18: {anyUnder18}");
            Console.WriteLine($"All above 16: {allAbove16}");

          
            var songs = new List<Song>
            {
                new Song { Title="Song1", DurationInSeconds=180 },
                new Song { Title="Song2", DurationInSeconds=240 },
                new Song { Title="Song3", DurationInSeconds=600 }
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstOver4Min = songs.First(s => s.DurationInSeconds > 240);
            var firstOver10MinSafe = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

            Console.WriteLine($"First: {firstSong.Title}, Last: {lastSong.Title}");
            Console.WriteLine($"First >4min: {firstOver4Min.Title}");
            Console.WriteLine($"Safe >10min: {(firstOver10MinSafe == null ? "None" : firstOver10MinSafe.Title)}");
        }
    }
}