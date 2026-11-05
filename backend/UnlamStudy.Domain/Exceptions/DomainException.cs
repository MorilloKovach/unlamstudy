namespace UnlamStudy.Domain.Exceptions;

/// <summary>
/// Excepción que representa la violación de una regla de negocio del dominio.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
