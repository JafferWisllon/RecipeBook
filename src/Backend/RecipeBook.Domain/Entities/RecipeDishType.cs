using RecipeBook.Domain.Enums;

namespace RecipeBook.Domain.Entities;

public class RecipeDishType : EntityBase
{
    public DishType Type { get; set; }
    public Guid RecipeId { get; private set; }
}
