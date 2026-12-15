using CommonTestUtilities.Entities;
using CommonTestUtilities.Identity;
using CommonTestUtilities.Repositories;
using RecipeBook.Application.UseCases.Recipe.DeleteById;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionsBase;
using Shouldly;
using System.Net;

namespace UseCasesTests.Recipe.DeleteById;

public class DeleteRecipeByIdUseCaseTests
{
    [Fact]
    public async Task Success()
    {
        var (user, _) = UserBuilder.Build();
        var recipe = RecipeBuilder.Build(user);

        var useCase = CreateUseCase(recipe, user);

        await useCase.Execute(recipe.Id).ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Validate_ShouldThrowException_WhenRecipeNotFound()
    {
        var (user, _) = UserBuilder.Build();
        var recipe = RecipeBuilder.Build(user);

        var useCase = CreateUseCase(recipe, user);

        var exception = await useCase.Execute(Guid.CreateVersion7()).ShouldThrowAsync<NotFoundException>();

        exception.GetStatusCode().ShouldBe(HttpStatusCode.NotFound);

        exception.GetErrorMessages().ShouldSatisfyAllConditions(errorMessages =>
        {
            errorMessages.Count.ShouldBe(1);
            errorMessages.ShouldContain(ResourceMessagesException.VALIDATION_RECIPE_NOT_FOUND);
        });
    }

    private static DeleteRecipeByIdUseCase CreateUseCase(
        RecipeBook.Domain.Entities.Recipe recipe,
        RecipeBook.Domain.Entities.User user)
    {
        var loggedUser = ILoggedUserBuilder.Build(user);
        var recipeWriteOnlyRepository = new IRecipeWriteOnlyRepositoryBuilder()
            .DeleteById(recipe.Id, user.Id)
            .Build();

        return new DeleteRecipeByIdUseCase(recipeWriteOnlyRepository, loggedUser);
    }
}
