using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class ForArrays
    {
     
        static void Main(string[] args)
        {
            int[] luckyNumbers = { 3, 7, 9, 13, 21, 27 };

            for (int i = 0; i < luckyNumbers.Length; i++)
            {
                Console.WriteLine("Lucky number " + (i + 1) + ": " + luckyNumbers[i]);
            }
        }
    }

}

