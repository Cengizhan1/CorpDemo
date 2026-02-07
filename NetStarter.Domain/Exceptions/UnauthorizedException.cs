namespace NetStarter.Domain.Exceptions;

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Yetkilendirme gerekli.")
        : base(401, message) { }
}
