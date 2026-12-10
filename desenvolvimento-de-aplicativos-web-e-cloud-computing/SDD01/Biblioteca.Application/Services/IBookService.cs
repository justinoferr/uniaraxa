using Biblioteca.Application.DTOs;

namespace Biblioteca.Application.Services;

public interface IBookService
{
    IReadOnlyList<BookResponse> GetAll();
    BookResponse GetById(int id);
    BookResponse Add(BookRequest request);
    void Update(int id, BookRequest request);
    void Delete(int id);
}
