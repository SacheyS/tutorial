using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    
        internal class MathHelper
        {
            public static int Cube(int number)
            {
                return number * number * number;
            }

         
        }

        internal class StaticMethods
        {
            static void Main(string[] args)
            {
                int result = MathHelper.Cube(5);

                Console.WriteLine("Cube of 5 is: " + result);
            }
        }
}



