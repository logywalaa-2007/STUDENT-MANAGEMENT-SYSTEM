using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
   public class Credit : Student
    {
        public double GPA = 0;

        public Credit(int id, string name, string status) : base(id, name, status) { }

        public string[] Courses = { "Programming Fundamentals", "Math 1", "Discrete Math", "Physics", "Intro to Computers", "English", "Logic Design" };
        public int[] Hours = { 3, 3, 3, 3, 2, 2, 3 };
        public string[] Grades = new string[7];

        public void SetGPA(double[] x)
        {
            double sum = 0;
            int sumHours = 0;

            for (int i = 0; i < 7; i++)
            {
                sum += Hours[i] * x[i];
                sumHours += Hours[i];
                Grades[i] = AssignGrades(x[i]);
            }

            GPA = Math.Round(sum / sumHours, 2);
        }

        private string AssignGrades(double g)
        {
            if (g > 3.7 && g <= 4.0) return "A";
            else if (g > 3.3) return "A-";
            else if (g > 3.0) return "B+";
            else if (g > 2.3) return "B";
            else if (g > 2.0) return "C";
            else if (g > 1.0) return "C+";
            else if (g > 0.0) return "D";
            else return "F";
        }

        public void ShowGrades()
        {
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine($"{Courses[i]}: {Grades[i]}");
            }
            Console.WriteLine($"GPA: {GPA}");
        }

    }
}
