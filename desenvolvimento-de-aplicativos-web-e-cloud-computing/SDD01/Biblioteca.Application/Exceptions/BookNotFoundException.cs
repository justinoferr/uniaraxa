namespace Biblioteca.Application.Exceptions;

public class BookNotFoundException(int id) : Exception($"Livro {id} não encontrado.");
