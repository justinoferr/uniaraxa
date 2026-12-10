namespace Biblioteca.Domain.Exceptions;

public class DomainValidationException(string message) : Exception(message);
