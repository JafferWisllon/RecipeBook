using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.PasswordRecovery.ResetPassword;

public interface IResetPasswordUseCase
{
    Task Execute(RequestResetPasswordJson request);
}
