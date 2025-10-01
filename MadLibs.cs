using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class MadLibs
    {
        
        static void Main(string[] args)
        {
        

            Console.Write("Enter a name: ");
            string name = Console.ReadLine();

            Console.Write("Enter a place: ");
            string place = Console.ReadLine();

            Console.Write("Enter a favorite food: ");
            string food = Console.ReadLine();

            Console.Write("Enter an adjective: ");
            string adjective = Console.ReadLine();

            Console.Write("Enter an animal: ");
            string animal = Console.ReadLine();

            Console.WriteLine($"One day, {name} went to {place} with a {adjective} {animal}.");
            Console.WriteLine($"They shared a delicious plate of {food} together and had an amazing day! 💜");
        }
    }

}

