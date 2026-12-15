using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.Recipe.UpdateRecipeById;

public interface IUpdateRecipeByIdUseCase
{
    Task Execute(Guid recipeId, RequestRecipeJson request);
}
