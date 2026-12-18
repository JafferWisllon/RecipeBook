using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using RecipeBook.Domain.Dtos;
using RecipeBook.Domain.Entities;
using RecipeBook.Domain.Extensions;
using RecipeBook.Domain.Repositories.Recipe;

namespace RecipeBook.Infrastructure.DataAccess.Repositories;

internal sealed class RecipeRepository : IRecipeWriteOnlyRepository, IRecipeReadOnlyRepository, IRecipeUpdateOnlyRepository
{
    private readonly RecipeBookDbContext _context;

    public RecipeRepository(RecipeBookDbContext context) 
        => _context = context;

    public async Task Add(Recipe recipe)
    {
        await _context.Recipes.AddAsync(recipe);
    }

    public async Task<bool> DeleteById(Guid recipeId, Guid userId)
    {
        var rows = await _context
           .Recipes
           .Where(recipe => recipe.Active && recipe.Id == recipeId && recipe.UserId == userId)
           .ExecuteDeleteAsync();

        return rows > 0;
    }

    public async Task<IList<RecipeSummaryDto>> FilterRecipes(Guid userId, RecipeFilterDto filter)
    {
        var query = _context
            .Recipes
            .AsNoTracking()
            .Where(recipe => recipe.Active && recipe.UserId == userId);

        if(filter.CookTime is not null)
            query = query.Where(recipe => recipe.CookTime == filter.CookTime);

        if (filter.SearchTerm.IsNotEmpty())
            query = query.Where(recipe => recipe.Title.Contains(filter.SearchTerm) || recipe.Ingredients.Any(i => i.Item.Contains(filter.SearchTerm)));

        if(filter.DishTypes.Any())
            query = query.Where(recipe => recipe.DishTypes.Any(dt => filter.DishTypes.Contains(dt.Type)));
       
        return await query.Select(recipe => new RecipeSummaryDto(recipe.Id, recipe.Title)).ToListAsync();
    }

    public async Task<IList<RecipeSummaryDto>> GetRecentRecipes(Guid userId)
    {
        return await _context
                .Recipes
                .AsNoTracking()
                .Where(recipe => recipe.Active && recipe.UserId == userId)
                .OrderByDescending(recipe => recipe.Id)
                .Take(6)
                .Select(recipe => new RecipeSummaryDto(recipe.Id, recipe.Title))
                .ToListAsync();
    }

    async Task<Recipe?> IRecipeReadOnlyRepository.GetById(Guid recipeId, Guid userId)
    {
        return await GetFullRecipe()
            .AsNoTracking()
            .FirstOrDefaultAsync(recipe => recipe.Active && recipe.Id == recipeId && recipe.UserId == userId);
    }

    async Task<Recipe?> IRecipeUpdateOnlyRepository.GetById(Guid recipeId, Guid userId)
    {
        return await GetFullRecipe()
            .FirstOrDefaultAsync(recipe => recipe.Active && recipe.Id == recipeId && recipe.UserId == userId);
    }

    private IIncludableQueryable<Recipe, ICollection<RecipeDishType>> GetFullRecipe()
    {
        return _context
             .Recipes
             .Include(recipe => recipe.Ingredients)
             .Include(recipe => recipe.Instructions.OrderBy(instruction => instruction.Order))
             .Include(recipe => recipe.DishTypes);
    }
}
