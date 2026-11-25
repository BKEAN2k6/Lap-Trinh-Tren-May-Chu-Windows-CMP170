using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "An", Age = 16 },
            new Student { Id = 2, Name = "Binh", Age = 19 },
            new Student { Id = 3, Name = "Anh", Age = 17 },
            new Student { Id = 4, Name = "Cuong", Age = 15 },
            new Student { Id = 5, Name = "Dung", Age = 20 }
        };

        Console.WriteLine("a. Danh sach hoc sinh:");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nb. Hoc sinh tu 15 den 18 tuoi:");
        var cauB = students.Where(s => s.Age >= 15 && s.Age <= 18);

        foreach (var s in cauB)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nc. Hoc sinh co ten bat dau bang A:");
        var cauC = students.Where(s =>
            s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));

        foreach (var s in cauC)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        int tongTuoi = students.Sum(s => s.Age);
        Console.WriteLine($"\nd. Tong tuoi: {tongTuoi}");

        Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
        int tuoiMax = students.Max(s => s.Age);
        var cauE = students.Where(s => s.Age == tuoiMax);

        foreach (var s in cauE)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }

        Console.WriteLine("\nf. Sap xep tuoi tang dan:");
        var cauF = students.OrderBy(s => s.Age);

        foreach (var s in cauF)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
        }
    }
}
