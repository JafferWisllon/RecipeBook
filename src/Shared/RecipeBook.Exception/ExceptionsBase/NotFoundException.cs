using System.Net;

namespace RecipeBook.Exception.ExceptionsBase;

public class NotFoundException : RecipeBookException
{
    private readonly string _message;
    public NotFoundException(string message) => _message = message;
    public override List<string> GetErrorMessages() => [_message];

    public override HttpStatusCode GetStatusCode() => HttpStatusCode.NotFound;
}
