using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class GetSet
    {
    

class Movie
    {
        private string rating;
        public string title;
        public string director;

        // Constructor
        public Movie(string aTitle, string aDirector, string aRating)
        {
            title = aTitle;
            director = aDirector;
            Rating = aRating; // Using the property to set the rating
        }

        //Property with getter and setter
        public string Rating
        {
            get
            {
                // Returns the value of the rating field
                return rating;
            }
            set
            {
                // Only allows certain ratings
                if (value == "G" || value == "PG" || value == "PG-13" || value == "R" || value == "NR")
                {
                    rating = value;
                }
                else
                {
                    rating = "NR"; // Default if invalid rating is given
                }
            }
        }
    }

    class GettersAndSetters
    {
        static void Main(string[] args)
        {
            // Creating Movie objects
            Movie avengers = new Movie("The Avengers", "Joss Whedon", "PG-13");
            Movie barbie = new Movie("Barbie", "Greta Gerwig", "PG");
            Movie random = new Movie("Random Movie", "Unknown", "dog"); // invalid rating

            // ✅ Using getter
            Console.WriteLine(avengers.title + " Rating: " + avengers.Rating);
            Console.WriteLine(barbie.title + " Rating: " + barbie.Rating);
            Console.WriteLine(random.title + " Rating: " + random.Rating);

            // ✅ Using setter
            random.Rating = "R";
            Console.WriteLine(random.title + " Updated Rating: " + random.Rating);
        }
    }

}
}
