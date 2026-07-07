using IT_Library.Models;

namespace IT_Library.Services
{
    // LIFETIME: Transient
    // A brand-new BookService instance is created every time it is injected.
    // Good for lightweight, stateless services.
    //
    // Note: _books is static here purely to share seed data across transient instances
    // in this demo. In a real app you would use a database instead.
    public class BookService : IBookService
    {
        private static readonly List<Book> _books =
        [
            new Book { Id = 1, Title = "Clean Code",                Author = "Robert C. Martin", Year = 2008, IsAvailable = true  },
            new Book { Id = 2, Title = "The Pragmatic Programmer",  Author = "Andrew Hunt",       Year = 1999, IsAvailable = false },
            new Book { Id = 3, Title = "Design Patterns",           Author = "Gang of Four",      Year = 1994, IsAvailable = true  },
            new Book { Id = 4, Title = "Refactoring",               Author = "Martin Fowler",     Year = 2018, IsAvailable = true  },
        ];

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _books.Count > 0 ? _books.Max(b => b.Id) + 1 : 1;
            _books.Add(book);
        }

        public void Remove(int id)
        {
            var book = GetById(id);
            if (book is not null)
                _books.Remove(book);
        }
    }
}
