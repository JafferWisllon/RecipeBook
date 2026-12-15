using Microsoft.EntityFrameworkCore;
using RecipeBook.Domain.Extensions;
using RecipeBook.Exception;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;
using WebApiTests.InlineData;
using WebApiTests.Resources;

namespace WebApiTests.Recipe.DeleteById;

public class DeleteRecipeByIdTests : BaseIntegrationTest
{
    private const string REQUEST_URI = "api/recipes";
    private readonly UserIdentityManager _user1;
    public DeleteRecipeByIdTests(RecipeBookApplicationFactory factory) : base(factory)
    {
        _user1 = factory.User1;
    }

    [Fact]
    public async Task Success()
    {
        var recipe = _user1.GetRecipe();

        var response = await Delete($"{REQUEST_URI}/{recipe.Id}", accessToken: _user1.GetAccessToken());

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var recipeExists = await DbContext.Recipes.AnyAsync(r => r.Id == recipe.Id);

        recipeExists.ShouldBeFalse();
    }

    [Theory]
    [ClassData(typeof(CultureInlineData))]
    public async Task Validate_ShouldBeAnErrorResponse_WhenRecipeNotFound(string culture)
    {
        var response = await Delete($"{REQUEST_URI}/{Guid.CreateVersion7()}", accessToken: _user1.GetAccessToken(), culture: culture);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement.GetProperty("errors").EnumerateArray();

        var expectErrorMessage = ResourceMessagesException.ResourceManager.GetString("VALIDATION_RECIPE_NOT_FOUND", new CultureInfo(culture));

        errors.ShouldSatisfyAllConditions(errorsList =>
        {
            errorsList.Count().ShouldBe(1);
            errorsList.ShouldContain(error => error.GetString().IsNotEmpty() && error.GetString()!.Equals(expectErrorMessage));
        });
    }
}
