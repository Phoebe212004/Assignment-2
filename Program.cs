using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    public int studentID;
    public string name;
    public string course;
    public double grade;

    // Constructor
    public Student(int studentID, string name, string course, double grade)
    {
        this.studentID = studentID;
        this.name = name;
        this.course = course;
        this.grade = grade;
    }
}

class Program
{
    static void Main(string[] args)
    {
        string filePath = "students.txt";

        // ==========================
        // TASK 1: File Creation + Writing
        // ==========================

        List<Student> students = new List<Student>()
        {
            new Student(101, "John", "BSIT", 89),
            new Student(102, "Maria", "BSCS", 92),
            new Student(103, "Paul", "BSIT", 75),
            new Student(104, "Ana", "BSCS", 85),
            new Student(105, "Mark", "BSIT", 90)
        };

        // Write to file
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var s in students)
            {
                writer.WriteLine($"{s.studentID}, {s.name}, {s.course}, {s.grade}");
            }
        }

        Console.WriteLine("File created and data written successfully!\n");

        // ==========================
        // TASK 2: Read File + LINQ
        // ==========================

        List<Student> studentList = File.ReadAllLines(filePath)
            .Select(line =>
            {
                var parts = line.Split(',');
                return new Student(
                    int.Parse(parts[0]),
                    parts[1].Trim(),
                    parts[2].Trim(),
                    double.Parse(parts[3])
                );
            })
            .ToList();

        // 1. Students with Grade > 85
        Console.WriteLine("Students with Grade > 85");
        var highGrades = studentList
            .Where(s => s.grade > 85)
            .ToList();

        foreach (var s in highGrades)
        {
            Console.WriteLine($"{s.name} - {s.grade}");
        }

        // 2. Sorted by Grade (Descending)
        Console.WriteLine("\nSorted by Grade (Descending)");
        var sorted = studentList
            .OrderByDescending(s => s.grade)
            .ToList();

        foreach (var s in sorted)
        {
            Console.WriteLine($"{s.name} - {s.grade}");
        }

        // 3. Projection (Names Only)
        Console.WriteLine("\nStudent Names Only");
        var names = studentList
            .Select(s => s.name)
            .ToList();

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }

        // 4. Average Grade
        var average = studentList
            .Average(s => s.grade);

        Console.WriteLine($"\nAverage Grade: {average:F2}");
    }
}