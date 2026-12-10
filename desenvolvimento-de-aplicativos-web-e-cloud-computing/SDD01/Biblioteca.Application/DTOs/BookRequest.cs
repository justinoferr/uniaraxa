namespace Biblioteca.Application.DTOs;

public record BookRequest(string Title, string Author, int PublicationYear, bool Available);
