using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials
{
    internal class Student
    {
        public string name;
        public int age;
        public string course;

        public void SayHello()
        {
            Console.WriteLine("Hello! My name is " + name + ".");
            Console.WriteLine("I am " + age + " years old and I study " + course + ".");
        }
    }

    internal class ClassesAndObjects
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            student1.name = "Ivy";
            student1.age = 21;
            student1.course = "Computer Science";
            student1.SayHello();

            Student student2 = new Student();
            student2.name = "Mercy";
            student2.age = 22;
            student2.course = "Software Engineering";
            student2.SayHello();
        }
    }
}

