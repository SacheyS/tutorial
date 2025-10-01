using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorials
{
    internal class ObjectMethods
    {
        class Book
        {

        public string title;
        public string author;
        public int pages;

        public Book(string aTitle, string aAuthor, int aPages)
        {
            title = aTitle;
            author = aAuthor;
            pages = aPages;
        }

        public bool IsLongBook()
        {
            if (pages > 300)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

   
        static void Main(string[] args)
        {
            Book book1 = new Book("Harry Potter", "J.K. Rowling", 400);
            Book book2 = new Book("The Little Prince", "Antoine de Saint-Exupéry", 96);

            Console.WriteLine(book1.title + " is a long book: " + book1.IsLongBook());
            Console.WriteLine(book2.title + " is a long book: " + book2.IsLongBook());
        }
    }

}

