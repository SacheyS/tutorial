using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class MathMethods
    {
       
        static void Main(string[] args)
        {
            double a = -10;
            double b = 4.7;
            double x = 5;
            double y = 3;

            Console.WriteLine("Absolute value of a: " + Math.Abs(a));      // |a|
            Console.WriteLine("Power (x^y): " + Math.Pow(x, y));           // 5³ = 125
            Console.WriteLine("Square root of 16: " + Math.Sqrt(16));      // √16 = 4
            Console.WriteLine("Maximum of x and y: " + Math.Max(x, y));    // returns 5
            Console.WriteLine("Minimum of x and y: " + Math.Min(x, y));    // returns 3
            Console.WriteLine("Round of b: " + Math.Round(b));             // rounds 4.7 → 5
        }
    }

}

