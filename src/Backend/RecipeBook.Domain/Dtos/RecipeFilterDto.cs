using RecipeBook.Domain.Enums;

namespace RecipeBook.Domain.Dtos;

public record RecipeFilterDto
{
    public string? SearchTerm { get; init; }
    public CookTime? CookTime { get; init; }
    public IList<DishType>? DishTypes { get; init; } = [];
}
