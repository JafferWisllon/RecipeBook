using Bogus;
using RecipeBook.Communication.Enums;
using RecipeBook.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestRecipeJsonBuilder
{
    public static RequestRecipeJson Build()
    {
        return new Faker<RequestRecipeJson>()
            .RuleFor(recipe => recipe.Title, f => f.Commerce.ProductName())
            .RuleFor(recipe => recipe.CookTime, f => f.PickRandom<CookTime>())
            .RuleFor(recipe => recipe.Ingredients, f => f.Make(3, () => f.Commerce.Product()))
            .RuleFor(recipe => recipe.Instructions, f => Enumerable.Range(1, 3).Select(index => new RequestRecipeInstructionJson
            {
                Order = index,
                Description = f.Lorem.Sentence()
            }).ToList())
            .RuleFor(recipe => recipe.DishTypes, f => f.Make(2, () => f.PickRandom<DishType>()).ToList());
    }
}
