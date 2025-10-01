using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class Methods
    {
       
        static void Main(string[] args)
        {
            SayHi("Ivy", 22);
            SayHi("Brian", 25);
            SayHi("Sachey", 21);
        }

        // Method definition
        static void SayHi(string name, int age)
        {
            Console.WriteLine("Hi " + name + "! You are " + age + " years old.");
        }
    }

}

