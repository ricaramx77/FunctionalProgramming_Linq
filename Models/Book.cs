using System;
using System.Collections.Generic;
using System.Text;

namespace FunctionalProgramming_Linq.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime PublicationIntervalFirstDay { get; set; }
    }
}
