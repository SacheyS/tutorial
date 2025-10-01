using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class CubeProgram
    {
       
        static void Main(string[] args)
        {
            int result = Cube(5);
            Console.WriteLine("The cube is: " + result);
        }

        static int Cube(int num)
        {
            int cubeValue = num * num * num;
            return cubeValue;
        }
    }

}

