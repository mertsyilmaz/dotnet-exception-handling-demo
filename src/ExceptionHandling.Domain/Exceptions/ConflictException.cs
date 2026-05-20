namespace ExceptionHandling.Domain.Exceptions;

public class ConflictException : BusinessException
{
    public ConflictException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' already exists.", 409)
    {
    }
}