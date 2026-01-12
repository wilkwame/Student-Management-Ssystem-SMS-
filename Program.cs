using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Id;
    public List<int> Grades = new List<int>();
}

class Program
{
    static List<Student> students = new List<Student>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    AddGrade();
                    break;
                case "3":
                    CalculateAverage();
                    break;
                case "4":
                    DisplayStudents();
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\nStudent Grade Management System");
        Console.WriteLine("1. Add Student");
        Console.WriteLine("2. Add Grade");
        Console.WriteLine("3. Calculate Average");
        Console.WriteLine("4. Display Students");
        Console.WriteLine("5. Exit");
        Console.Write("Select an option: ");
    }

    static void AddStudent()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        Console.Write("Enter student ID: ");
        int id = int.Parse(Console.ReadLine());

        Student student = new Student();
        student.Name = name;
        student.Id = id;

        students.Add(student);
        Console.WriteLine("Student added successfully.");
    }

    static void AddGrade()
    {
        Console.Write("Enter student ID: ");
        int id = int.Parse(Console.ReadLine());

        Student student = students.Find(s => s.Id == id);

        if (student != null)
        {
            Console.Write("Enter grade: ");
            int grade = int.Parse(Console.ReadLine());
            student.Grades.Add(grade);
            Console.WriteLine("Grade added.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }

    static void CalculateAverage()
    {
        Console.Write("Enter student ID: ");
        int id = int.Parse(Console.ReadLine());

        Student student = students.Find(s => s.Id == id);

        if (student != null && student.Grades.Count > 0)
        {
            int total = 0;

            for (int i = 0; i < student.Grades.Count; i++)
            {
                total += student.Grades[i];
            }

            double average = (double)total / student.Grades.Count;
            Console.WriteLine("Average grade: " + average);
        }
        else
        {
            Console.WriteLine("No grades available or student not found.");
        }
    }

    static void DisplayStudents()
    {
        foreach (Student student in students)
        {
            Console.WriteLine("\nName: " + student.Name);
            Console.WriteLine("ID: " + student.Id);
            Console.Write("Grades: ");

            if (student.Grades.Count == 0)
            {
                Console.WriteLine("No grades");
            }
            else
            {
                foreach (int grade in student.Grades)
                {
                    Console.Write(grade + " ");
                }
                Console.WriteLine();
            }
        }
    }
}