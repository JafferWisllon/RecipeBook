using FluentValidation;
using RecipeBook.Application.UseCases.Shared.Validators;
using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.PasswordRecovery.ResetPassword;

public class ResetPasswordValidator : AbstractValidator<RequestResetPasswordJson>
{
    public ResetPasswordValidator()
    {
        RuleFor(request => request.NewPassword).Password();
    }
}
