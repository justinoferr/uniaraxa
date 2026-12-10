using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces;

public interface IBookRepository
{
    IReadOnlyList<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(int id);
    bool ExistsByTitleAndAuthor(string title, string author, int? ignoredId = null);
}
