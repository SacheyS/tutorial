using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class LogicalConditions
    
    {
        static void Main(string[] args)
        {
            bool isMale = true;
            bool isTall = false;

            //Using AND (&&)
            if (isMale && isTall)
            {
                Console.WriteLine("You are a tall male.");
            }
            else if (isMale && !isTall)
            {
                Console.WriteLine("You are a short male.");
            }
            else if (!isMale && isTall)
            {
                Console.WriteLine("You are tall but not male.");
            }
            else
            {
                Console.WriteLine("You are not male and not tall.");
            }

            Console.WriteLine("-------------------------");

            // Using OR (||)
            if (isMale || isTall)
            {
                Console.WriteLine("You are either male or tall (or both).");
            }
            else
            {
                Console.WriteLine("You are neither male nor tall.");
            }

            Console.WriteLine("-------------------------");

            //Combining && and ||
            if ((isMale && isTall) || (!isMale && isTall))
            {
                Console.WriteLine("At least one condition includes being tall.");
            }
            else
            {
                Console.WriteLine("None of the conditions involve being tall.");
            }
        }
    }

}

