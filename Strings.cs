using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class Strings
    {
       
        static void Main(string[] args)
        {
            // Declare strings
            string firstName = "Ivy";
            string lastName = "Jeruto";

            // Concatenation
            string fullName = firstName + " " + lastName;
            Console.WriteLine("Full Name: " + fullName);

            // Using interpolation
            Console.WriteLine("Hello, my name is" + firstName +lastName);

            // String length
            Console.WriteLine("Length of first name: " + firstName.Length);

            // Convert to upper and lower case
            Console.WriteLine(firstName.ToUpper());
            Console.WriteLine(lastName.ToLower());

            // Accessing specific characters
            Console.WriteLine("First letter of first name: " + firstName[0]);
            Console.WriteLine("Last letter of last name: " + lastName[lastName.Length - 1]);

            // Substring
            string part = fullName.Substring(0, 3);
            Console.WriteLine("Substring (0–3): " + part);

            // Contains and IndexOf
            Console.WriteLine("Does the name contain 'vy'? " + firstName.Contains("vy"));
            Console.WriteLine("Index of 'J' in last name: " + lastName.IndexOf('J'));

            // Replace
            string replaced = fullName.Replace("Ivy", "Sachey");
            Console.WriteLine("After replace: " + replaced);

            
        }
    }

}

