namespace RecipeBook.Domain.Repositories.VerificationCode;

public interface IVerificationCodeWriteOnlyRepository
{
    Task Replace(RecipeBook.Domain.Entities.VerificationCode verificationCode);
    Task Delete(RecipeBook.Domain.Entities.VerificationCode verificationCode);
}
