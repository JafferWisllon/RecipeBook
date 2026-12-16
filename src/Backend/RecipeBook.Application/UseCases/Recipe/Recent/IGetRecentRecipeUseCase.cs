using RecipeBook.Communication.Responses;

namespace RecipeBook.Application.UseCases.Recipe.Recent;

public interface IGetRecentRecipeUseCase
{
    Task<ResponseRecipesJson> Execute();
}