using CommonTestUtilities.Requests;
using RecipeBook.Application.UseCases.Recipe;
using RecipeBook.Communication.Enums;
using RecipeBook.Exception;
using Shouldly;
using System.Diagnostics.CodeAnalysis;

namespace Validators.Tests.Recipe;

public class RecipeValidatorTests
{
    [Fact]
    public void Success()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("      ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "<Pending>")]
    public void Validate_ShouldHaveError_WhenTitleIsEmpty(string title)
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Title = title;

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_TITLE_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTitleIsTooLong()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Title = new string('a', 251);

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_TITLE_MAX_LENGTH));
        });
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(999)]
    public void Validate_ShouldHaveError_WhenCookTimeIsInvalid(int cookTime)
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.CookTime = (CookTime)cookTime;

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_COOK_TIME_INVALID));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDishTypesIsEmpty()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.DishTypes = [];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_DISH_TYPES_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDishTypeIsInvalid()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.DishTypes = [(DishType)999];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_DISH_TYPE_INVALID));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenIngredientsIsEmpty()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Ingredients = [];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENTS_REQUIRED));
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("      ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "<Pending>")]
    public void Validate_ShouldHaveError_WhenIngredientIsEmpty(string ingredient)
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Ingredients = [ingredient!];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENT_ITEM_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenIngredientIsTooLong()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Ingredients = [new string('a', 251)];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INGREDIENT_ITEM_MAX_LENGTH));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenInstructionsIsEmpty()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Instructions = [];

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTIONS_REQUIRED));
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_ShouldHaveError_WhenInstructionOrderIsInvalid(int order)
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Instructions[0].Order = order;

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_ORDER_INVALID));
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("      ")]
    [SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters", Justification = "<Pending>")]
    public void Validate_ShouldHaveError_WhenInstructionDescriptionIsEmpty(string description)
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Instructions[0].Description = description;

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_DESCRIPTION_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenInstructionDescriptionIsTooLong()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Instructions[0].Description = new string('a', 2001);

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_DESCRIPTION_MAX_LENGTH));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenInstructionOrdersAreDuplicated()
    {
        // Arrange
        var request = RequestRecipeJsonBuilder.Build();
        request.Instructions[1].Order = request.Instructions[0].Order;

        var validator = new RecipeValidator();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_RECIPE_INSTRUCTION_ORDER_DUPLICATED));
        });
    }
}
