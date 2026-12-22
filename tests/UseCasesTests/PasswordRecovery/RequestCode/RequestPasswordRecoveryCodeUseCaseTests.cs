using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Requests;
using RecipeBook.Application.UseCases.PasswordRecovery.RequestCode;
using RecipeBook.Communication.Requests;
using Shouldly;

namespace UseCasesTests.PasswordRecovery.RequestCode;

public class RequestPasswordRecoveryCodeUseCaseTests
{
    [Fact]
    public async Task Success_WhenUserExists()
    {
        var (user, _) = UserBuilder.Build();
        var request = new RequestPasswordRecoveryJson
        {
            Email = user.Email,
        };

        var useCase = CreateUseCase(user);

        await useCase.Execute(request).ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Success_WhenUserDoesNotExists()
    {
        var request = RequestPasswordRecoveryJsonBuilder.Build();

        var useCase = CreateUseCase();

        await useCase.Execute(request).ShouldNotThrowAsync();
    }

    private static RequestPasswordRecoveryCodeUseCase CreateUseCase(RecipeBook.Domain.Entities.User? user = null)
    {
        var unitOfWork = IUnityOfWorkBuilder.Build();
        var verificationCodeRepository = IVerificationCodeWriteOnlyRepositoryBuilder.Build();
        var userRepository = new IUserReadOnlyRepositoryBuilder();
        if (user is not null)
            userRepository.GetByEmail(user);

        return new RequestPasswordRecoveryCodeUseCase(userRepository.Build(), verificationCodeRepository, unitOfWork);
    }
}
