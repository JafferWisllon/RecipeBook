using Mapster;
using RecipeBook.Communication.Responses;
using RecipeBook.Domain.Identity;
using RecipeBook.Domain.Repositories.Recipe;

namespace RecipeBook.Application.UseCases.Recipe.Recent;

public class GetRecentRecipeUseCase : IGetRecentRecipeUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IRecipeReadOnlyRepository _repository;

    public GetRecentRecipeUseCase(ILoggedUser loggedUser, IRecipeReadOnlyRepository repository)
    {
        _loggedUser = loggedUser;
        _repository = repository;
    }

    public async Task<ResponseRecipesJson> Execute()
    {
        var recipes = await _repository.GetRecentRecipes(_loggedUser.GetUserId());

        var response = new ResponseRecipesJson
        {
            Recipes = recipes.Adapt<List<ResponseRecipeSummaryJson>>()
        };

        return response;
    }
}