namespace Biblioteca.Application.DTOs;

public record BookResponse(int Id, string Title, string Author, int PublicationYear, bool Available);
