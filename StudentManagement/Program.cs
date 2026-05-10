using System;
using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Interfaces;
using StudentManagement.Managers;

namespace StudentManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IGradeCalculator gradeCalculator = new GradeCalculator();

            Student student1 = new Student(1, "Alice", gradeCalculator);
            student1.AddOrUpdateMarks("Math", 85);
            student1.AddOrUpdateMarks("Science", 90);
            student1.DisplayStudentInfo();

            Console.WriteLine();

            Student student2 = new Student(2, "Bob", gradeCalculator);
            student2.AddOrUpdateMarks("Math", 75);
            student2.AddOrUpdateMarks("Science", 80);
            student2.DisplayStudentInfo();

           StudentManager manager = new StudentManager();

           manager.AddStudent(student1);
           manager.AddStudent(student2);

             Console.WriteLine("\nAll Students:");
            manager.DisplayAllStudents();
            Student topStudent = manager.StudentWithHighestAverage();
            if (topStudent != null)
            {
                Console.WriteLine($"Student with highest average: {topStudent.Name} with average marks {topStudent.GetAverageMarks():F2}");
            }


        }
    }
}