using Mapster;
using RecipeBook.Communication.Requests;
using RecipeBook.Communication.Responses;
using RecipeBook.Domain.Dtos;
using RecipeBook.Domain.Identity;
using RecipeBook.Domain.Repositories.Recipe;

namespace RecipeBook.Application.UseCases.Recipe.Filter;

public class FilterRecipesUseCase : IFilterRecipesUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IRecipeReadOnlyRepository _repository;

    public FilterRecipesUseCase(ILoggedUser loggedUser, IRecipeReadOnlyRepository repository)
    {
        _loggedUser = loggedUser;
        _repository = repository;
    }

    public async Task<ResponseRecipesJson> Execute(RequestFilterRecipesJson? request)
    {
        var filter = request is null ? new RecipeFilterDto() :
            new RecipeFilterDto
            {
                SearchTerm = request.SearchTerm,
                CookTime = (Domain.Enums.CookTime?)request.CookTime,
                DishTypes = request.DishTypes.Select(dishType => (Domain.Enums.DishType)dishType).ToList()
            };

        var recipes = await _repository.FilterRecipes(_loggedUser.GetUserId(), filter);

        return new ResponseRecipesJson
        {
            Recipes = recipes.Adapt<IList<ResponseRecipeSummaryJson>>()
        };
    }
}
