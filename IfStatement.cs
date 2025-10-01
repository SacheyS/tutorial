using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class IfStatement
    {
        static void Main(string[] args)
            {
                Console.Write("Enter a number: ");
                int number = Convert.ToInt32(Console.ReadLine());

                CheckNumber(number);
            }

            static void CheckNumber(int num)
            {
                if (num > 0)
                {
                    Console.WriteLine("The number is positive.");
                }
                else if (num < 0)
                {
                    Console.WriteLine("The number is negative.");
                }
                else
                {
                    Console.WriteLine("The number is zero.");
                }
            }
        }
    }

