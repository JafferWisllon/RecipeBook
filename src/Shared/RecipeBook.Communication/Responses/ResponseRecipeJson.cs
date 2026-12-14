using RecipeBook.Communication.Enums;

namespace RecipeBook.Communication.Responses;

public class ResponseRecipeJson
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public IList<string> Ingredients { get; set; } = [];
    public IList<ResponseInstructionJson> Instructions { get; set; } = [];
    public IList<DishType> DishTypes { get; set; } = [];
    public CookTime CookTime { get; set; }
}

