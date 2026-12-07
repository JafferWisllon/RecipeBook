namespace RecipeBook.Domain.Entities;

public class RecipeIngredient : EntityBase
{
    public string Item { get; set; } = string.Empty;
    public Guid RecipeId { get; private set; }
}
