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

            Console.WriteLine("Absolute value of a: " + Math.Abs(a));      
            Console.WriteLine("Power (x^y): " + Math.Pow(x, y));          
            Console.WriteLine("Square root of 16: " + Math.Sqrt(16));      
            Console.WriteLine("Maximum of x and y: " + Math.Max(x, y));    
            Console.WriteLine("Minimum of x and y: " + Math.Min(x, y));   
            Console.WriteLine("Round of b: " + Math.Round(b));             
        }
    }

}

