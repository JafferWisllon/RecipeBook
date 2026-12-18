using RecipeBook.Communication.Requests;
using RecipeBook.Communication.Responses;

namespace RecipeBook.Application.UseCases.Recipe.Filter;

public interface IFilterRecipesUseCase
{
    Task<ResponseRecipesJson> Execute(RequestFilterRecipesJson? request);
}
