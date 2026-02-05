using FunctionalProgramming_Linq.Data;
using FunctionalProgramming_Linq.Models;

class Program
{
    static void Main(string[] args)
    { 
        var books = new List<Book>
        {
            new Book { Id = 1, Title = "Refactoring", Author = "MartinFowler", PublicationIntervalFirstDay = new DateTime(1999, 7, 8) },
            new Book { Id = 2, Title = "Patterns of Enterprise Application Architecture", Author = "MartinFowler", PublicationIntervalFirstDay = new DateTime(2002, 11, 15) },
            new Book { Id = 3, Title = "Domain-Driven Design", Author = "EricEvans", PublicationIntervalFirstDay = new DateTime(2003, 8, 30) },
            new Book { Id = 4, Title = "Continuous Delivery", Author = "JezHumble", PublicationIntervalFirstDay = new DateTime(2010, 3, 27) },
            new Book { Id = 5, Title = "Refactoring 2nd Edition", Author = "MartinFowler", PublicationIntervalFirstDay = new DateTime(2018, 11, 20) }
        };

        var repository = new BookRepository(books);

        var displayBooks = repository.GetDisplayBooks();

        Console.WriteLine("Books authored by Martin Fowler (newer to older):");

        foreach (var book in displayBooks)
        {
            Console.WriteLine($"{book.Title} - {book.PublicationIntervalFirstDay.ToShortDateString()}");
        }
    }
}
