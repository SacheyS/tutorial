using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class GuessingGame
    {
        
        static void Main(string[] args)
        {
            int secretNumber = 7;   // The number the player must guess
            int guess = 0;          // Variable to store user’s guess
            int guessCount = 0;     // How many tries used
            int guessLimit = 3;     // Maximum tries allowed
            bool outOfGuesses = false;

            Console.WriteLine("Welcome to the Guessing Game!");
            Console.WriteLine("You have 3 chances to guess the secret number between 1 and 10.");

    
            while (guess != secretNumber && !outOfGuesses)
            {
                if (guessCount < guessLimit)
                {
                    Console.Write("Enter your guess: ");
                    guess = Convert.ToInt32(Console.ReadLine());
                    guessCount++;
                }
                else
                {
                    outOfGuesses = true;
                }
            }

            if (outOfGuesses)
            {
                Console.WriteLine("You’ve run out of guesses. Better luck next time!");
            }
            else
            {
                Console.WriteLine("Congratulations! You guessed the correct number!");
            }
        }
    }

}

