using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials
{
    
    static class MathTools
    {
        public static void SayHi()
        {
            Console.WriteLine("Hello from MathTools!");
        }

        public static int Square(int number)
        {
            return number * number;
        }

        public static int Cube(int number)
        {
            return number * number * number;
        }
    }

    internal class StaticClass
    {
        static void Main(string[] args)
        {
            
            MathTools.SayHi();

            Console.WriteLine("Square of 4 is: " + MathTools.Square(4));
            Console.WriteLine("Cube of 3 is: " + MathTools.Cube(3));
        }
    }
}
