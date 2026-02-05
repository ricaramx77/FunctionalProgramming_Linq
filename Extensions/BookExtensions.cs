using FunctionalProgramming_Linq.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FunctionalProgramming_Linq.Extensions
{
    public static class BookExtensions
    {
        public static IEnumerable<Book> AuthoredBy(this IEnumerable<Book> books, string authorName) 
        {
            return books.Where(b => b.Author == authorName); 
        }

        public static IEnumerable<Book> NewerToOlder(this IEnumerable<Book> books)
        {
            return books.OrderByDescending(b => b.PublicationIntervalFirstDay);
        }
    }
}
