using Moq;
using RecipeBook.Domain.Repositories.Recipe;

namespace CommonTestUtilities.Repositories;

public class IRecipeWriteOnlyRepositoryBuilder
{
    private readonly Mock<IRecipeWriteOnlyRepository> _mock;

    public IRecipeWriteOnlyRepositoryBuilder()
    {
        _mock = new Mock<IRecipeWriteOnlyRepository>();
    }

    public IRecipeWriteOnlyRepositoryBuilder DeleteById(Guid recipeId, Guid userId)
    {
        _mock.Setup(repository => repository.DeleteById(recipeId, userId)).ReturnsAsync(true);
        return this;
    }

    public IRecipeWriteOnlyRepository Build() => _mock.Object;
}
