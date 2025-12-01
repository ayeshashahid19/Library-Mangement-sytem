using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMangementSystem
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public Author Author { get; set; }
        public Category Category { get; set; }

    }
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }

        // Initialize List
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        // Initialize List
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

}
