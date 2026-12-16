using CommonTestUtilities.Entities;
using CommonTestUtilities.Identity;
using CommonTestUtilities.Repositories;
using RecipeBook.Application.Mappings;
using RecipeBook.Application.UseCases.Recipe.Recent;
using Shouldly;

namespace UseCasesTests.Recipe.Recent;

public class GetRecentRecipeUseCaseTests
{
    [Fact]
    public async Task Success_WhenRepositoryReturnsRecipes()
    {
        var (user, _) = UserBuilder.Build();
        var recipe = RecipeBuilder.Build(user);

        var useCase = CreateUseCase(user, [recipe]);

        var result = await useCase.Execute();

        result.ShouldNotBeNull();
        result.Recipes.Count.ShouldBe(1);
        result.Recipes[0].Id.ShouldBe(recipe.Id);
        result.Recipes[0].Title.ShouldBe(recipe.Title);
    }

    [Fact]
    public async Task Success_WhenRepositoryReturnsNoRecipes()
    {
        var (user, _) = UserBuilder.Build();

        var useCase = CreateUseCase(user, []);

        var result = await useCase.Execute();

        result.ShouldNotBeNull();
        result.Recipes.ShouldNotBeNull();
        result.Recipes.ShouldBeEmpty();
    }

    private static GetRecentRecipeUseCase CreateUseCase(
        RecipeBook.Domain.Entities.User user,
        IList<RecipeBook.Domain.Entities.Recipe> recipes)
    {
        var loggedUser = ILoggedUserBuilder.Build(user);
        var recipeReadOnlyRepository = new IRecipeReadOnlyRepositoryBuilder()
            .GetRecentRecipes(user, recipes)
            .Build();

        return new GetRecentRecipeUseCase(loggedUser, recipeReadOnlyRepository);
    }
}