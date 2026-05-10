using System;
using System.Linq;
using System.Collections.Generic;
using StudentManagement.Interfaces;



namespace StudentManagement.Models
{
    public class Student
    {
        public int Id { get; }
        public string Name { get; }
        private readonly Dictionary<string, double> _marks;

        private readonly IGradeCalculator _gradeCalculator;

        public Student(int id, string name, IGradeCalculator gradeCalculator)
        {
            Id = id;
            Name = name;
            _gradeCalculator = gradeCalculator;
            _marks = new Dictionary<string, double>();
        }

        public void AddOrUpdateMarks(string subject, int marks)
        {
            if(marks < 0 || marks > 100)
            {
                throw new Exception("Marks should be between 0 and 100.");
            }

            _marks[subject] = marks;
        }

        public double GetAverageMarks()
        {
            if(_marks.Count == 0)
            {
                return 0;
            }
            return _marks.Values.Average();
        }


        public string GetGrade()
        {
            double averageMarks = GetAverageMarks();
            return _gradeCalculator.CalculateGrade(averageMarks);
        }

        public void DisplayStudentInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine("Marks:");
            foreach(var mark in _marks)
            {
                Console.WriteLine($"{mark.Key}: {mark.Value}");
            }
            Console.WriteLine($"Average Marks: {GetAverageMarks():F2}");
            Console.WriteLine($"Grade: {GetGrade()}");
        }


        
    }

}