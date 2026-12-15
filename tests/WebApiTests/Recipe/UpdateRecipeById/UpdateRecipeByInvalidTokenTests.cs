using CommonTestUtilities.Requests;
using Shouldly;
using System.Net;

namespace WebApiTests.Recipe.UpdateRecipeById;

public class UpdateRecipeByInvalidTokenTests : BaseIntegrationTest
{
    private const string REQUEST_URI = "api/recipes";
    private readonly string _tokenUserNotExistDatabase;
    public UpdateRecipeByInvalidTokenTests(RecipeBookApplicationFactory factory) : base(factory)
    {
        _tokenUserNotExistDatabase = factory.TOKEN_USER_NOT_FOUND_IN_DATABASE;
    }

    [Fact]
    public async Task Validate_ShouldBeAnErrorResponse_WhenAccessTokenIsInvalid()
    {
        var request = RequestRecipeJsonBuilder.Build();

        var response = await Put($"{REQUEST_URI}/{Guid.CreateVersion7()}", request, accessToken: "tokenInvalid");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Validate_ShouldBeAnErrorResponse_WhenAccessTokenIsMissing()
    {
        var request = RequestRecipeJsonBuilder.Build();

        var response = await Put($"{REQUEST_URI}/{Guid.CreateVersion7()}", request, accessToken: string.Empty);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Validate_ShouldBeAnErrorResponse_WhenUserFromAcessTokenDoesNotExist()
    {
        var request = RequestRecipeJsonBuilder.Build();

        var response = await Put($"{REQUEST_URI}/{Guid.CreateVersion7()}", request, accessToken: _tokenUserNotExistDatabase);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
