using Biblioteca.Domain.Exceptions;

namespace Biblioteca.Domain.Entities;

public class Book
{
    public int Id { get; private set; }
    public string Title { get; }
    public string Author { get; }
    public int PublicationYear { get; }
    public bool Available { get; }

    public Book(string title, string author, int publicationYear, bool available)
    {
        Title = RequireText(title, "Título");
        Author = RequireText(author, "Autor");
        PublicationYear = RequireValidYear(publicationYear);
        Available = available;
    }

    public void AssignId(int id)
    {
        if (Id != 0)
        {
            throw new InvalidOperationException("O id do livro não pode ser alterado.");
        }
        Id = id;
    }

    private static string RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{fieldName} é obrigatório.");
        }
        return value.Trim();
    }

    private static int RequireValidYear(int publicationYear)
    {
        if (publicationYear <= 0 || publicationYear > DateTime.Now.Year)
        {
            throw new DomainValidationException($"O ano de publicação deve estar entre 1 e {DateTime.Now.Year}.");
        }
        return publicationYear;
    }
}
