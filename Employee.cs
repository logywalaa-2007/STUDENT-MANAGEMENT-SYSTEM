using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    public class Employee
    {
        private string empName = "AHMED"; private string empPass = "123";

        public bool Authentication(string name, string pass)
        {
            return name.Trim().ToUpper() == empName && pass == empPass;
        }

        public string DisplayName()
        { return empName; }

        public void SetStudentGrade(General s, double[] g)
        {
            s.SetGrade(g);
        }

        public void SetStudentGPA(Credit s, double[] g)
        {
            s.SetGPA(g);
        }

    }
}
