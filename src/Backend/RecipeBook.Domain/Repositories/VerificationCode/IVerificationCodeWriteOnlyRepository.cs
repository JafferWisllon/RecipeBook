namespace RecipeBook.Domain.Repositories.VerificationCode;

public interface IVerificationCodeWriteOnlyRepository
{
    Task Add(RecipeBook.Domain.Entities.VerificationCode verificationCode);
}
