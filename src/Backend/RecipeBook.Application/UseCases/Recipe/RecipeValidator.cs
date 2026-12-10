using FluentValidation;
using RecipeBook.Communication.Requests;
using RecipeBook.Exception;

namespace RecipeBook.Application.UseCases.Recipe;

public class RecipeValidator : AbstractValidator<RequestRecipeJson>
{
    public RecipeValidator()
    {
        RuleFor(recipe => recipe.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_TITLE_REQUIRED)
            .MaximumLength(250)
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_TITLE_MAX_LENGTH);

        RuleFor(recipe => recipe.CookTime)
            .IsInEnum()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_COOK_TIME_INVALID);

        RuleFor(recipe => recipe.DishTypes)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_DISH_TYPES_REQUIRED);

        RuleForEach(recipe => recipe.DishTypes)
            .IsInEnum()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_DISH_TYPE_INVALID);

        RuleFor(recipe => recipe.Ingredients)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENTS_REQUIRED);

        RuleForEach(recipe => recipe.Ingredients)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENT_ITEM_REQUIRED)
            .MaximumLength(250)
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENT_ITEM_MAX_LENGTH);

        RuleFor(recipe => recipe.Instructions)
            .NotEmpty()
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTIONS_REQUIRED);

        RuleFor(recipe => recipe.Instructions)
            .Must(instructions => instructions is null || instructions.Select(i => i.Order).Distinct().Count() == instructions.Count)
            .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_ORDER_DUPLICATED);

        RuleForEach(recipe => recipe.Instructions).ChildRules(instruction =>
        {
            instruction.RuleFor(i => i.Order)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_ORDER_INVALID);

            instruction.RuleFor(i => i.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_DESCRIPTION_REQUIRED)
                .MaximumLength(2000)
                .WithMessage(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_DESCRIPTION_MAX_LENGTH);
        });
    }
}
