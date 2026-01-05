using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }
        public double GPA { get; set; }
    }

    static List<Student> students = new List<Student>
    {
        new Student { Id = 1, FullName = "Ali Karimov", Age = 18, Group = "A1", GPA = 3.5 },
        new Student { Id = 2, FullName = "Vali Tursunov", Age = 19, Group = "A1", GPA = 3.8 },
        new Student { Id = 3, FullName = "Dilshod Akbarov", Age = 20, Group = "B1", GPA = 2.9 },
        new Student { Id = 4, FullName = "Malika Ismoilova", Age = 18, Group = "A2", GPA = 4.0 },
        new Student { Id = 5, FullName = "Aziza Qodirova", Age = 21, Group = "B1", GPA = 3.2 },
        new Student { Id = 6, FullName = "Jasmin Aliyeva", Age = 19, Group = "A2", GPA = 3.9 },
        new Student { Id = 7, FullName = "Bekzod Rahimov", Age = 22, Group = "C1", GPA = 2.5 },
        new Student { Id = 8, FullName = "Sarvar Abdullayev", Age = 20, Group = "B2", GPA = 3.6 },
        new Student { Id = 9, FullName = "Madina Yo‘ldosheva", Age = 18, Group = "A1", GPA = 3.7 },
        new Student { Id = 10, FullName = "Shahzod Xolmatov", Age = 21, Group = "C1", GPA = 3.0 }
    };

    static void Main(string[] args)
    {
        // 1-topshiriq:
        var answer1 = students
            .Where(s => s.Age > 20)
            .Select(s => s.FullName)
            .ToList();
        Console.WriteLine("20 yoshdan katta talabalar:");
        foreach (var name in answer1)
        {
            Console.WriteLine(name);
        }
        // 2-topshiriq:
        var answer2 = students
            .Where(s => s.GPA > 3.5)
            .OrderByDescending(s => s.GPA)
            .ToList();
        Console.WriteLine("\nGPA si 3.5 dan yuqori bo'lgan");
        foreach (var student in answer2)
            Console.WriteLine(student.FullName);

        //3-topshiriq:

        Console.WriteLine("\nFaqat A1 guruhidagi talabalar:");

        var answer3 = students
            .Where(s => s.Group == "A1")
            .ToList();

        foreach (var student in answer3)
            Console.WriteLine(student.FullName);

        //4-topshiriq:

        Console.WriteLine("\nFaqat ismlar");

        var answer4 = students
            .Select(s => s.FullName)
            .ToList();
        foreach (var name in answer4)
            Console.WriteLine(name);

        //5-topshiriq:

        Console.WriteLine("\nEng yosh student:");

        var answer5 = students
            .OrderBy(s => s.Age)
            .FirstOrDefault();

        Console.WriteLine(answer5.FullName);

        //6-topshiriq:

        Console.WriteLine("\nGPA bo'yicha kamayish taritibida:");

        var answer6 = students
            .OrderByDescending(s => s.GPA)
            .ToList();
        foreach (var student in answer6)
            Console.WriteLine(student.FullName);

        //7-topshiriq:
        Console.WriteLine("\nGuruhlar bo'yicha talabalar soni:");

        var answer7 = students
            .GroupBy(s => s.Group)
            .Select(g => new { Group = g.Key, Count = g.Count() })
            .ToList();

        foreach (var group in answer7)
            Console.WriteLine($"Guruh: {group.Group}, Talabalar soni: {group.Count}");

        //8-topshiriq:

        var answer8 = students
            .Average(s => s.GPA);

        Console.WriteLine($"O'rtacha GPA: {answer8}");

        //9-topshiriq:

        Console.WriteLine("\nYoshi 18 20 oralig'idagi talabalar:");

        var answer9 = students
            .Where(s => s.Age >= 18 && s.Age <= 20)
            .ToList();

        foreach (var student in answer9)
            Console.WriteLine(student.FullName);

        //10-topshiriq:

        Console.WriteLine("\nGPA si eng yuqori bo'lgan 3 ta talabalar:");

        var answer10 = students
            .OrderByDescending(s => s.GPA)
            .Take(3)
            .ToList();

        foreach (var student in answer10)
            Console.WriteLine(student.FullName);
    }
}
