using StudentManagement.Interfaces;

namespace StudentManagement.Services
{
   public class GradeCalculator : IGradeCalculator
    {
        public string CalculateGrade(double averageScore)
        {
            if (averageScore >= 90)
            {
                return "A";
            }
            else if (averageScore >= 80)
            {
                return "B";
            }
            else if (averageScore >= 70)
            {
                return "C";
            }
            else if (averageScore >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }
    }
}