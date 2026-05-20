namespace ExceptionHandling.Domain.Exceptions;

public class NotFoundException : BusinessException
{
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' was not found.", 404)
    {
    }
}