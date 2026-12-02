using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNIVIRSTY_SYSTEM.models
{
    internal class student
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public int age { get; set; }

        public student(int StudentID, string Name, int age)
        {
            this.StudentID = StudentID;
            this.Name = Name;
            this.age = age;
        }

        public override string ToString()
        {
            string studentstring = $"Student ID: {StudentID}\nStudent Name: {Name}\nStudent Age: {age}";
            return studentstring;
        }

    }
}
