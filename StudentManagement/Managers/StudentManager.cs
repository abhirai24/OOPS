using StudentManagement.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement.Managers
{
    public class StudentManager
    {
        private readonly List<Student> _students;

        public StudentManager()
        {
            _students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            if(student == null)
            {
                throw new ArgumentNullException(nameof(student), "Student cannot be null.");
            }
            _students.Add(student);
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);

        }
        public void DisplayAllStudents()
        {
            foreach(var student in _students)
            {
                student.DisplayStudentInfo();
                Console.WriteLine("-----------------------");
            }
        }

        public Student StudentWithHighestAverage()
        {
            if(_students.Count == 0)
            {
                return null;
            }
            return _students.OrderByDescending(s => s.GetAverageMarks()).First();
        }
    }  
}