using Mapster;
using RecipeBook.Communication.Requests;
using RecipeBook.Communication.Responses;
using RecipeBook.Domain.Entities;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("UseCasesTests")]
namespace RecipeBook.Application.Mappings;

internal static class MapsterConfiguration
{
    internal static void Configure()
    {
        TypeAdapterConfig<RequestRegisterUserAccountJson, User>
            .NewConfig()
            .Ignore(destination => destination.Password);

        TypeAdapterConfig<RequestRecipeJson, Recipe>
            .NewConfig()
            .Map(destination => destination.Ingredients, source => source.Ingredients.Select(ingredient => new RecipeIngredient
            {
                Item = ingredient
            }))
            .Map(destination => destination.DishTypes, source => source.DishTypes.Select(dishType => new RecipeDishType
            {
                Type = (Domain.Enums.DishType)dishType
            }));

        TypeAdapterConfig<Recipe, ResponseRecipeJson>
            .NewConfig()
            .Map(destination => destination.Ingredients, entity => entity.Ingredients.Select(ingredient => ingredient.Item))
            .Map(destination => destination.DishTypes, entity => entity.DishTypes.Select(dishType => dishType.Type));
    }
}
