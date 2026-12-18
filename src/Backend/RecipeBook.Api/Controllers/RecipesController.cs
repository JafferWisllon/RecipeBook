using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeBook.Application.UseCases.Recipe.DeleteById;
using RecipeBook.Application.UseCases.Recipe.Filter;
using RecipeBook.Application.UseCases.Recipe.GetById;
using RecipeBook.Application.UseCases.Recipe.Recent;
using RecipeBook.Application.UseCases.Recipe.Register;
using RecipeBook.Application.UseCases.Recipe.UpdateRecipeById;
using RecipeBook.Communication.Requests;
using RecipeBook.Communication.Responses;

namespace RecipeBook.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RecipesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredRecipeJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromServices] IRegisterRecipeUseCase useCase,
        [FromBody] RequestRecipeJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }

    [HttpGet("{recipeId}")]
    [ProducesResponseType(typeof(ResponseRecipeJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid recipeId, [FromServices] IGetRecipeByIdUseCase useCase)
    {
        var recipe = await useCase.Execute(recipeId);
        return Ok(recipe);
    }

    [HttpDelete("{recipeId}")]
    [ProducesResponseType(typeof(ResponseRecipeJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid recipeId, [FromServices] IDeleteRecipeByIdUseCase useCase)
    {
        await useCase.Execute(recipeId);
        return NoContent();
    }

    [HttpPut("{recipeId}")]
    [ProducesResponseType(typeof(ResponseRecipeJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid recipeId,
        [FromBody] RequestRecipeJson request,
        [FromServices] IUpdateRecipeByIdUseCase useCase)
    {
        await useCase.Execute(recipeId, request);
        return NoContent();
    }

    [HttpGet("recent")]
    [ProducesResponseType(typeof(ResponseRecipesJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecent([FromServices] IGetRecentRecipeUseCase useCase)
    {
        var recipes = await useCase.Execute();
        return Ok(recipes);
    }

    [HttpPost("filter")]
    [ProducesResponseType(typeof(ResponseRecipesJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> Filter(
        [FromServices] IFilterRecipesUseCase useCase,
        [FromBody] RequestFilterRecipesJson? request)
    {
        var recipes = await useCase.Execute(request);
        return Ok(recipes);
    }
}
