using CommonTestUtilities.Entities;
using CommonTestUtilities.Identity;
using CommonTestUtilities.Repositories;
using RecipeBook.Application.Mappings;
using RecipeBook.Application.UseCases.Recipe.GetById;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionsBase;
using Shouldly;
using System.Net;

namespace UseCasesTests.Recipe.GetById;

public class GetRecipeByIdUseCaseTests
{
    static GetRecipeByIdUseCaseTests()
    {
        MapsterConfiguration.Configure();
    }

    [Fact]
    public async Task Success()
    {
        var (user, _) = UserBuilder.Build();
        var recipe = RecipeBuilder.Build(user);
        
        var useCase = CreateUseCase(recipe, user);

        var result = await useCase.Execute(recipe.Id);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(recipe.Id);
        result.Title.ShouldBe(recipe.Title);

        result.Instructions.Select(c => c.Order).ShouldBeInOrder(SortDirection.Ascending);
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

    private static GetRecipeByIdUseCase CreateUseCase(RecipeBook.Domain.Entities.Recipe recipe, RecipeBook.Domain.Entities.User user)
    {
        var loggedUser = ILoggedUserBuilder.Build(user);
        var recipeReadOnlyRepository = new IRecipeReadOnlyRepositoryBuilder().GetById(recipe).Build();
        return new GetRecipeByIdUseCase(recipeReadOnlyRepository, loggedUser);
    }
}
