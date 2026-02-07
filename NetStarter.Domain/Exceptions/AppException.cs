namespace NetStarter.Domain.Exceptions;


public class AppException : Exception
{
    public int StatusCode { get; }
    public List<string>? Errors { get; }
    public Dictionary<string, List<string>>? ValidationErrors { get; }

    public AppException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }

    public AppException(int statusCode, List<string> errors) : base("Birden fazla hata oluştu.")
    {
        StatusCode = statusCode;
        Errors = errors;
    }

    public AppException(int statusCode, Dictionary<string, List<string>> validationErrors) : base("Doğrulama hatası.")
    {
        StatusCode = statusCode;
        ValidationErrors = validationErrors;
    }
}
