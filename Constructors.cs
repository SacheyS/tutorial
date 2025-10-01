using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_Constructors
{
    internal class Student
    {
        public string name;
        public int age;
        public string course;

        public Student(string aName, int aAge, string aCourse)
        {
            name = aName;
            age = aAge;
            course = aCourse;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Course: " + course);
            Console.WriteLine();
        }
    }

    internal class Constructors
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Ivy", 21, "Computer Science");
            Student student2 = new Student("Mercy", 22, "Software Engineering");
            Student student3 = new Student("Zamzam", 23, "Information Technology");

            student1.DisplayInfo();
            student2.DisplayInfo();
            student3.DisplayInfo();
        }
    }
}

