using CommonTestUtilities.Entities;
using CommonTestUtilities.Identity;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Requests;
using RecipeBook.Application.Mappings;
using RecipeBook.Application.UseCases.Recipe.Register;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionsBase;
using Shouldly;

namespace UseCases.Tests.Recipe.Register;

public class RegisterRecipeUseCaseTests
{
    static RegisterRecipeUseCaseTests()
    {
        MapsterConfiguration.Configure();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestRecipeJsonBuilder.Build();

        var userCase = CreateUseCase();

        var result = await userCase.Execute(request);

        result.ShouldNotBeNull();
        result.Id.ShouldNotBe(Guid.Empty);
        result.Title.ShouldBe(request.Title);
    }

    [Fact]
    public async Task Validate_ShouldThrowException_WhenTitleIsEmpty()
    {
        var request = RequestRecipeJsonBuilder.Build();
        request.Title = string.Empty;

        var userCase = CreateUseCase();

        var exception = await userCase.Execute(request).ShouldThrowAsync<ErrorOnValidationException>();
        exception.GetErrorMessages().ShouldSatisfyAllConditions(errorMessages =>
        {
            errorMessages.Count.ShouldBe(1);
            errorMessages.ShouldContain(ResourceMessagesException.VALIDATION_RECIPE_TITLE_REQUIRED);
        });
    }

    private RegisterRecipeUseCase CreateUseCase()
    {
        var unitOfWork = IUnityOfWorkBuilder.Build();
        var recipeWriteOnlyRepository = new IRecipeWriteOnlyRepositoryBuilder().Build();
        var (user, _) = UserBuilder.Build();
        var loggedUser = ILoggedUserBuilder.Build(user);

        return new RegisterRecipeUseCase(recipeWriteOnlyRepository, loggedUser, unitOfWork);
    }
}
