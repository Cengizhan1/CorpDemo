namespace NetStarter.Domain.Exceptions;


public class BadRequestException : AppException
{
    public BadRequestException(string message)
        : base(400, message) { }

    public BadRequestException(List<string> errors)
        : base(400, errors) { }
}
