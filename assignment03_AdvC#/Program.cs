namespace assignment03_AdvC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
        {
            new Book("1", "C# Basics", new string[]{"Amr"}, new DateTime(2005,2,5), 44.55m),
            new Book("2", "OOP", new string[]{"Mai","Saad"}, new DateTime(2004,9,18), 55.66m),
            new Book("3", "Advanced C", new string[]{"John"}, new DateTime(2020,12,10), 66.77m)
        };

            Console.WriteLine(" a. User Defined Delegate :");
            LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetTitle));

            Console.WriteLine("\n b. BCL Delegate (Func<>) :");
            LibraryEngine.ProcessBooksWithFunc(books, BookFunctions.GetAuthors);

            Console.WriteLine("\nc. Anonymous Method (GetISBN) :");
            LibraryEngine.ProcessBooksWithFunc(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("\n d. Lambda Expression (GetPublicationDate) :");
            LibraryEngine.ProcessBooksWithFunc(books, b => b.PublicationDate.ToShortDateString());
        }
    }
}
