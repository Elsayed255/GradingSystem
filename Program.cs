using System;
using System.Collections.Generic;
using System.IO;

namespace StudentGradingSystem
{
    public enum Grade
    {
        A,
        B,
        C,
        D,
        F
    }

    public class Student
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public Grade StudentGrade { get; set; }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, ID: {Id}, Grade: {StudentGrade}");
        }
    }

    public class GraduateStudent : Student
    {
        public string ThesisTitle { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Thesis Title: {ThesisTitle}");
        }
    }

    public class UndergraduateStudent : Student
    {
        public string Major { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Major: {Major}");
        }
    }

    public class Program
    {
        private static List<Student> students = new List<Student>();

        public static void Main(string[] args)
        {
            try
            {
                LoadStudentsFromFile("students.txt");
                foreach (var student in students)
                {
                    student.DisplayInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        private static void LoadStudentsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file was not found.");
            }

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length < 3) continue;

                Student student;
                if (parts[0].Trim() == "Graduate")
                {
                    student = new GraduateStudent
                    {
                        Name = parts[1].Trim(),
                        Id = int.Parse(parts[2].Trim()),
                        ThesisTitle = parts[3].Trim(),
                        StudentGrade = (Grade)Enum.Parse(typeof(Grade), parts[4].Trim())
                    };
                }
                else
                {
                    student = new UndergraduateStudent
                    {
                        Name = parts[1].Trim(),
                        Id = int.Parse(parts[2].Trim()),
                        Major = parts[3].Trim(),
                        StudentGrade = (Grade)Enum.Parse(typeof(Grade), parts[4].Trim())
                    };
                }
                students.Add(student);
            }
        }
    }
}
