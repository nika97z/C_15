using C_15.Models;

namespace C_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> myLibrary = new List<Book>();

            Book book1 = new Book("George Orwell", "1984");
            Book book2 = new Book("Harper Lee", "To Kill a Mockingbird");
            Book book3 = new Book("J.R.R. Tolkien", "The Hobbit");
         

            myLibrary.AddRange(book1, book2, book3);

            myLibrary.Insert(0, new Book("Jane Austen", "Pride and Prejudice"));

            Console.WriteLine(myLibrary.Count());

            myLibrary.RemoveAt(3);

            foreach (Book book in myLibrary)
            {
                Console.WriteLine(book);
            }

            myLibrary.Clear();

            Console.WriteLine(myLibrary.Count());
        }
    }
}
