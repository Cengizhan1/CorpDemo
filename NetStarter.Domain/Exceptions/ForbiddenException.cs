namespace NetStarter.Domain.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Bu işlem için yetkiniz yok.")
        : base(403, message) { }
}
