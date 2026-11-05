namespace UnlamStudy.Domain.Exceptions;

/// <summary>
/// Se lanza cuando no fue posible entregar un correo transaccional.
/// </summary>
public class EmailDeliveryException : Exception
{
    public EmailDeliveryException(string message)
        : base(message)
    {
    }

    public EmailDeliveryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
