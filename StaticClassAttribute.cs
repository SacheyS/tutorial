using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tutorials
{
    internal class Book
    {
        // Static attribute shared by all Book objects
        public static int bookCount = 0;

        public string title;
        public string author;

        // Constructor
        public Book(string aTitle, string aAuthor)
        {
            title = aTitle;
            author = aAuthor;
            bookCount++; // Increments count whenever a book is created
        }
    }

    internal class StaticClassAttribute
    {
        static void Main(string[] args)
        {
            // Creating two Book objects
            Book book1 = new Book("Harry Potter", "J.K. Rowling");
            Book book2 = new Book("The Lord of the Rings", "J.R.R. Tolkien");

            // Accessing static variable
            Console.WriteLine("Number of books created: " + Book.bookCount);
        }
    }
}


