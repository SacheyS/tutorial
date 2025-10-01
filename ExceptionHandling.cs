using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class ExceptionHandling
    {
        static void Main(string[] args)
        {
            try
            {
                
                Console.Write("Enter a number: ");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter another number: ");
                int num2 = Convert.ToInt32(Console.ReadLine());
                int result = num1 / num2;

                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException)
            {
                // Catches when user tries to divide by zero
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
            catch (FormatException)
            {
                // Catches when user enters invalid input
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (Exception ex)
            {
                // Catches any other unexpected error
                Console.WriteLine("Something went wrong: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Program finished running.");
            }
        }
    }

}

