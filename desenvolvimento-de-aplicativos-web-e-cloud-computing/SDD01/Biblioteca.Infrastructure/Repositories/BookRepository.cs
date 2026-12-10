using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly List<Book> _books = [];
    private readonly Lock _booksLock = new();
    private int _lastId;

    public IReadOnlyList<Book> GetAll()
    {
        lock (_booksLock)
        {
            return _books.ToList();
        }
    }

    public Book? GetById(int id)
    {
        lock (_booksLock)
        {
            return _books.FirstOrDefault(book => book.Id == id);
        }
    }

    public void Add(Book book)
    {
        lock (_booksLock)
        {
            book.AssignId(++_lastId);
            _books.Add(book);
        }
    }

    public void Update(Book book)
    {
        lock (_booksLock)
        {
            var index = _books.FindIndex(storedBook => storedBook.Id == book.Id);
            if (index >= 0)
            {
                _books[index] = book;
            }
        }
    }

    public void Delete(int id)
    {
        lock (_booksLock)
        {
            _books.RemoveAll(book => book.Id == id);
        }
    }

    public bool ExistsByTitleAndAuthor(string title, string author, int? ignoredId = null)
    {
        lock (_booksLock)
        {
            return _books.Any(book =>
                book.Id != ignoredId
                && string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase)
                && string.Equals(book.Author, author, StringComparison.OrdinalIgnoreCase));
        }
    }
}
