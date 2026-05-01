using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

        public Student(int id, string name, string status)
        {
            ID = id;
            Name = name;
            Status = status;
        }

        public int GetId() { return ID; }
        public string GetName() { return Name; }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"ID: {ID}\nName: {Name}");
        }

    }

}
