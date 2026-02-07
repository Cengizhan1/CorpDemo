namespace NetStarter.Domain.Exceptions;

public class ValidationException : AppException
{
    public ValidationException(Dictionary<string, List<string>> validationErrors)
        : base(400, validationErrors) { }
}
