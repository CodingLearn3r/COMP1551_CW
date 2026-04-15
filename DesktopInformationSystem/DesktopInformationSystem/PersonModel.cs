using System;

namespace DesktopInformationSystem
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
    }

    public class Admin : Person
    {
        public double Salary { get; set; }
        public string WorkType { get; set; }
        public int WorkingHours { get; set; }
    }

    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }
    }
}
