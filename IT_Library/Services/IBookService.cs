using IT_Library.Models;

namespace IT_Library.Services
{
    // The interface defines the CONTRACT — what a book service CAN do.
    // The controller only depends on this interface, never on the concrete class.
    // This is the "D" in SOLID: Depend on abstractions, not concretions.
    public interface IBookService
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        void Add(Book book);
        void Remove(int id);
    }
}
