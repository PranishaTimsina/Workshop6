using System;
using System.Collections.Generic;
using System.Linq;

namespace Task4
{
    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Projection Task 
            var numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squares = numbers.Select(x => x * x).ToList();
            Console.WriteLine("Squares: " + string.Join(", ", squares));

            // Filtering Task 
            var books = new List<Book>
            {
                new Book { Title="C# Basics", Price=950 },
                new Book { Title="Advanced .NET", Price=1500 },
                new Book { Title="LINQ In Action", Price=1200 }
            };

            var premium = books.Where(b => b.Price > 1000).ToList();
            Console.WriteLine("Premium Books:");
            foreach (var b in premium)
                Console.WriteLine($"{b.Title} - {b.Price}");

            // Sorting Task 
            var students = new List<Student>
            {
                new Student { Name="Pranisha" },
                new Student { Name="Amit" },
                new Student { Name="Barsha" }
            };

            var ordered = students.OrderBy(s => s.Name).ToList();
            Console.WriteLine("Sorted Students:");
            foreach (var s in ordered)
                Console.WriteLine(s.Name);
        }
    }
}