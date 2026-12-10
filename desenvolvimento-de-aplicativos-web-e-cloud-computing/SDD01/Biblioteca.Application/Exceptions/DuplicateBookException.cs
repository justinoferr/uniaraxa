namespace Biblioteca.Application.Exceptions;

public class DuplicateBookException(string title, string author)
    : Exception($"Já existe o livro '{title}' de '{author}'.");
