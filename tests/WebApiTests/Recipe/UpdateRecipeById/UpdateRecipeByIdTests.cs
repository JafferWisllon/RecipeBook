using CommonTestUtilities.Requests;
using Microsoft.EntityFrameworkCore;
using RecipeBook.Domain.Extensions;
using RecipeBook.Exception;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;
using WebApiTests.InlineData;
using WebApiTests.Resources;

namespace WebApiTests.Recipe.UpdateRecipeById;

public class UpdateRecipeByIdTests : BaseIntegrationTest
{
    private const string REQUEST_URI = "api/recipes";
    private readonly UserIdentityManager _user1;
    public UpdateRecipeByIdTests(RecipeBookApplicationFactory factory) : base(factory)
    {
        _user1 = factory.User1;
    }

    [Fact]
    public async Task Success()
    {
        var recipe = _user1.GetRecipe();
        var request = RequestRecipeJsonBuilder.Build();

        var response = await Put($"{REQUEST_URI}/{recipe.Id}", request, accessToken: _user1.GetAccessToken());

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var updatedRecipe = await DbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Instructions)
            .Include(recipe => recipe.DishTypes)
            .FirstOrDefaultAsync(r => r.Id == recipe.Id);

        updatedRecipe.ShouldNotBeNull();
        updatedRecipe.Title.ShouldBe(request.Title);
        updatedRecipe.Ingredients.Count.ShouldBe(request.Ingredients.Count);
        updatedRecipe.Instructions.Count.ShouldBe(request.Instructions.Count);
        updatedRecipe.DishTypes.Count.ShouldBe(request.DishTypes.Count);
    }

    [Theory]
    [ClassData(typeof(CultureInlineData))]
    public async Task Validate_ShouldBeAnErrorResponse_WhenRecipeNotFound(string culture)
    {
        var request = RequestRecipeJsonBuilder.Build();

        var response = await Put($"{REQUEST_URI}/{Guid.CreateVersion7()}", request, accessToken: _user1.GetAccessToken(), culture: culture);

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

    [Theory]
    [ClassData(typeof(CultureInlineData))]
    public async Task Validate_ShouldBeAnErrorResponse_WhenTitleIsEmpty(string culture)
    {
        var recipe = _user1.GetRecipe();
        var request = RequestRecipeJsonBuilder.Build();
        request.Title = string.Empty;

        var response = await Put($"{REQUEST_URI}/{recipe.Id}", request, accessToken: _user1.GetAccessToken(), culture: culture);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        await using var responseBody = await response.Content.ReadAsStreamAsync();

        var responseData = await JsonDocument.ParseAsync(responseBody);

        var errors = responseData.RootElement.GetProperty("errors").EnumerateArray();

        var expectErrorMessage = ResourceMessagesException.ResourceManager.GetString("VALIDATION_RECIPE_TITLE_REQUIRED", new CultureInfo(culture));

        errors.ShouldSatisfyAllConditions(errorsList =>
        {
            errorsList.Count().ShouldBe(1);
            errorsList.ShouldContain(error => error.GetString().IsNotEmpty() && error.GetString()!.Equals(expectErrorMessage));
        });
    }
}
