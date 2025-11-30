using System;
using System.Collections.Generic;
using System.IO;
namespace Test;
struct Student
{
    public int Id;
    public string Name;
    public string Group;
    public byte Age;
    public static void PrintHeader()
    {
        Console.WriteLine("| ID | Name           | Group  | Age |");
        Console.WriteLine("--------------------------------------");
    }
    public void Print()
    {
        Console.WriteLine($"| {Id,-2} | {Name,-14} | {Group,-6} | {Age,-3} |");
    }
}
class App
{
    public static void Main(string[] args)
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "students.csv");
        string[] studentsFromFile;
        try
        {
            studentsFromFile = File.ReadAllLines(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка читання файлу: {ex.Message}");
            return;
        }
        List<Student> studentsList = new List<Student>();
        for (int i = 1; i < studentsFromFile.Length; i++)
        {
            string line = studentsFromFile[i];
            string[] parts = line.Split(',');

            if (parts.Length < 4)
            {
                Console.WriteLine($"Рядок {i} пропущено: недостатньо даних");
                continue;
            }
            if (!int.TryParse(parts[0], out int id))
            {
                Console.WriteLine($"Рядок {i} пропущено: неправильний ID");
                continue;
            }
            if (!byte.TryParse(parts[3], out byte age))
            {
                Console.WriteLine($"Рядок {i} пропущено: неправильний Age");
                continue;
            }
            Student newStudent = new Student
            {
                Id = id,
                Name = parts[1],
                Group = parts[2],
                Age = age
            };
            studentsList.Add(newStudent);
        }
        Student[] students = studentsList.ToArray();
        if (students.Length > 0)
        {
            Student.PrintHeader();
        }
        foreach (var s in students)
        {
            s.Print();
        }
    }
}