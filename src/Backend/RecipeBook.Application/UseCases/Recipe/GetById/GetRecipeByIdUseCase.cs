using Mapster;
using RecipeBook.Communication.Responses;
using RecipeBook.Domain.Identity;
using RecipeBook.Domain.Repositories.Recipe;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionsBase;

namespace RecipeBook.Application.UseCases.Recipe.GetById;

public class GetRecipeByIdUseCase : IGetRecipeByIdUseCase
{
    private readonly IRecipeReadOnlyRepository _recipeReadOnlyRepository;
    private readonly ILoggedUser _loggedUser;

    public GetRecipeByIdUseCase(IRecipeReadOnlyRepository recipeReadOnlyRepository, ILoggedUser loggedUser)
    {
        _recipeReadOnlyRepository = recipeReadOnlyRepository;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseRecipeJson> Execute(Guid recipeId)
    {
        var loggedUser = _loggedUser.GetUserId();
        var recipe = await _recipeReadOnlyRepository.GetById(recipeId, loggedUser);

        if (recipe is null)
            throw new NotFoundException(ResourceMessagesException.VALIDATION_RECIPE_NOT_FOUND);

        return recipe.Adapt<ResponseRecipeJson>();
    }
}
