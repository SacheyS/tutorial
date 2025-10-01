using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class ExponentFunction
    {
       
        static void Main(string[] args)
        {
            Console.Write("Enter base number: ");
            int baseNum = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter exponent: ");
            int power = Convert.ToInt32(Console.ReadLine());

            int result = GetPower(baseNum, power);

            Console.WriteLine($"{baseNum} raised to the power of {power} is {result}");
        }

        static int GetPower(int baseNum, int power)
        {
            int result = 1;
            for (int i = 1; i <= power; i++)
            {
                result = result * baseNum;
            }
            return result;
        }
    }

}

