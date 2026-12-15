using RecipeBook.Domain.Identity;
using RecipeBook.Domain.Repositories.Recipe;
using RecipeBook.Exception;
using RecipeBook.Exception.ExceptionsBase;

namespace RecipeBook.Application.UseCases.Recipe.DeleteById;

public class DeleteRecipeByIdUseCase : IDeleteRecipeByIdUseCase
{
    private readonly IRecipeWriteOnlyRepository _repository;
    private readonly ILoggedUser _loggedUser;

    public DeleteRecipeByIdUseCase(IRecipeWriteOnlyRepository repository, ILoggedUser loggedUser)
    {
        _repository = repository;
        _loggedUser = loggedUser;
    }

    public async Task Execute(Guid recipeId)
    {
        var deleted = await _repository.DeleteById(recipeId, _loggedUser.GetUserId());
        if (deleted is false)
            throw new NotFoundException(ResourceMessagesException.VALIDATION_RECIPE_NOT_FOUND);
    }
}
