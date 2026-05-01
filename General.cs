using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    public class General : Student
    {
        public string[] Courses = { "Physics", "Programming", "Discrete Math", "IT", "IS" };
        public double[] Grades = new double[5]; 
        public string[] Degrees = new string[5];

        public General(int id, string name, string status) : base(id, name, status)
        {
            for (int i = 0; i < 5; i++)
            {
                Grades[i] = 0;
                Degrees[i] = "Not Assigned";
            }
        }

        public void SetGrade(double[] g)
        {
            for (int i = 0; i < 5; i++)
            {
                Grades[i] = g[i];

                if (g[i] >= 85) Degrees[i] = "Excellent";
                else if (g[i] >= 75) Degrees[i] = "Very Good";
                else if (g[i] >= 65) Degrees[i] = "Good";
                else if (g[i] >= 50) Degrees[i] = "Pass";
                else Degrees[i] = "Fail";
            }
        }

        public void Display()
        {
            Console.WriteLine("Type: General\n");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Course: {Courses[i]}\t Grade: {Grades[i]}\t Degree: {Degrees[i]}");
            }
        }

    }

}
