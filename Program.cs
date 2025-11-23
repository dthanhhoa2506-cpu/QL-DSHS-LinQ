using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Tao danh sach hoc sinh
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "An", Age = 16 },
                new Student { Id = 2, Name = "Binh", Age = 18 },
                new Student { Id = 3, Name = "Anh Tu", Age = 15 },
                new Student { Id = 4, Name = "Chi", Age = 17 },
                new Student { Id = 5, Name = "Dung", Age = 19 }
            };

            // a. In toan bo danh sach hoc sinh
            Console.WriteLine("a. Danh sach hoc sinh:");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // b. Tim hoc sinh co tuoi tu 15 den 18
            Console.WriteLine("\nb. Hoc sinh co tuoi tu 15 den 18:");
            var age15To18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in age15To18)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // c. Tim hoc sinh co ten bat dau bang chu 'A'
            Console.WriteLine("\nc. Hoc sinh co ten bat dau bang 'A':");
            var nameStartsWithA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in nameStartsWithA)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // d. Tinh tong tuoi cua tat ca hoc sinh
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine($"\nd. Tong tuoi cua hoc sinh: {totalAge}");

            // e. Tim hoc sinh nho tuoi nhat
            Console.WriteLine("\ne. Hoc sinh nho tuoi nhat:");
            int minAge = students.Min(s => s.Age);
            var youngest = students.Where(s => s.Age == minAge);
            foreach (var s in youngest)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // f. Sap xep danh sach theo tuoi tang dan
            Console.WriteLine("\nf. Danh sach sap xep theo tuoi tang dan:");
            var sortedList = students.OrderBy(s => s.Age);
            foreach (var s in sortedList)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }
    }
}
