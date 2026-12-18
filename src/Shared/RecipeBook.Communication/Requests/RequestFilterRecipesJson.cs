using RecipeBook.Communication.Enums;

namespace RecipeBook.Communication.Requests;

public class RequestFilterRecipesJson
{
    public string? SearchTerm { get; set; }
    public CookTime? CookTime { get; set; }
    public IList<DishType>? DishTypes { get; set; } = [];
}
