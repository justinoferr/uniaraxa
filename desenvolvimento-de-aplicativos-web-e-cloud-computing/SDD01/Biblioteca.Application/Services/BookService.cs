using Biblioteca.Application.DTOs;
using Biblioteca.Application.Exceptions;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

public class BookService(IBookRepository bookRepository) : IBookService
{
    private readonly Lock _writeLock = new();

    public IReadOnlyList<BookResponse> GetAll() =>
        bookRepository.GetAll().Select(ToResponse).ToList();

    public BookResponse GetById(int id) => ToResponse(FindBook(id));

    public BookResponse Add(BookRequest request)
    {
        var book = ToBook(request);
        lock (_writeLock)
        {
            EnsureUnique(book);
            bookRepository.Add(book);
        }
        return ToResponse(book);
    }

    public void Update(int id, BookRequest request)
    {
        var book = ToBook(request);
        lock (_writeLock)
        {
            FindBook(id);
            EnsureUnique(book, id);
            book.AssignId(id);
            bookRepository.Update(book);
        }
    }

    public void Delete(int id)
    {
        lock (_writeLock)
        {
            FindBook(id);
            bookRepository.Delete(id);
        }
    }

    private Book FindBook(int id) =>
        bookRepository.GetById(id) ?? throw new BookNotFoundException(id);

    private void EnsureUnique(Book book, int? ignoredId = null)
    {
        if (bookRepository.ExistsByTitleAndAuthor(book.Title, book.Author, ignoredId))
        {
            throw new DuplicateBookException(book.Title, book.Author);
        }
    }

    private static Book ToBook(BookRequest request) =>
        new(request.Title, request.Author, request.PublicationYear, request.Available);

    private static BookResponse ToResponse(Book book) =>
        new(book.Id, book.Title, book.Author, book.PublicationYear, book.Available);
}
