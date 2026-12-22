using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.PasswordRecovery.RequestCode;

public interface IRequestPasswordRecoveryCodeUseCase
{
    Task Execute(RequestPasswordRecoveryJson request);
}
