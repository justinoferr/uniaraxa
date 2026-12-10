using Biblioteca.Application.DTOs;
using Biblioteca.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers;

[ApiController]
[Route("api/livros")]
public class BooksController(IBookService bookService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<BookResponse>> GetAll() => Ok(bookService.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<BookResponse> GetById(int id) => Ok(bookService.GetById(id));

    [HttpPost]
    public ActionResult<BookResponse> Add(BookRequest request)
    {
        var book = bookService.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, BookRequest request)
    {
        bookService.Update(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        bookService.Delete(id);
        return NoContent();
    }
}
