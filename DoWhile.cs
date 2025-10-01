using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class DoWhile
    {
   
        static void Main(string[] args)
        {
            int j = 1;

            do
            {
                Console.WriteLine("Count: " + j);
                j++;
            }
            while (j <= 5);
        }
    }

}
