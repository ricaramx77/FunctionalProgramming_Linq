using FunctionalProgramming_Linq.Extensions;
using FunctionalProgramming_Linq.Models;

namespace FunctionalProgramming_Linq.Data
{
    public class BookRepository
    {
        private readonly IEnumerable<Book> Books;

        public BookRepository(IEnumerable<Book> books)
        {
            Books = books;
        }

        public IEnumerable<Book> GetDisplayBooks() => Books
            .AuthoredBy("MartinFowler")
            .NewerToOlder()
            .ToList();
    }
}
