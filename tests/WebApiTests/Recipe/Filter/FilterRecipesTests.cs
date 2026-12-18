using RecipeBook.Communication.Enums;
using RecipeBook.Communication.Requests;
using RecipeBook.Domain.Extensions;
using Shouldly;
using System.Net;
using System.Text.Json;
using WebApiTests;
using WebApiTests.Resources;

namespace WebApi.Tests.Recipe.Filter;

public class FilterRecipesTests : BaseIntegrationTest
{
    private const string REQUEST_URI = "/api/recipes/filter";

    private readonly UserIdentityManager _user1;

    public FilterRecipesTests(RecipeBookApplicationFactory factory) : base(factory)
    {
        _user1 = factory.User1;
    }

    [Fact]
    public async Task Success()
    {
        var recipe = _user1.GetRecipe();

        var request = new RequestFilterRecipesJson
        {
            SearchTerm = recipe.Title,
            CookTime = (CookTime)recipe.CookTime,
            DishTypes = recipe.DishTypes.Select(dishType => (DishType)dishType.Type).ToList()
        };

        var response = await Post(REQUEST_URI, request, accessToken: _user1.GetAccessToken());

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var recipes = responseData.RootElement.GetProperty("recipes").EnumerateArray();

        recipes.ShouldSatisfyAllConditions(recipesList =>
        {
            recipesList.Count().ShouldBeGreaterThan(0);
            recipesList.ShouldContain(element =>
                element.GetProperty("id").GetGuid() == recipe.Id &&
                element.GetProperty("title").GetString().IsNotEmpty() &&
                element.GetProperty("title").GetString()!.Equals(recipe.Title));
        });
    }
}