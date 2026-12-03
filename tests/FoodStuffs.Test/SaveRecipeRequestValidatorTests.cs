using FoodStuffs.Model.Events.Recipes;
using FoodStuffs.Model.Events.Recipes.Models;
using Xunit;

namespace FoodStuffs.Test;

public class SaveRecipeRequestValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n")]
    public void Recipe_valid_when_directions_empty(string? directions)
    {
        var recipe = new SaveRecipeRequest(0, "null", directions!, string.Empty, 10, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.False(result.IsFailed);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("Really Long_Name! @ llsla;lad;lsf asdflk;asdfjkl;jkl;asd")]
    public void Recipe_valid_when_directions_not_empty(string directions)
    {
        var recipe = new SaveRecipeRequest(0, "null", directions, string.Empty, 10, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n")]
    public void Recipe_invalid_when_name_empty(string? recipeName)
    {
        var recipe = new SaveRecipeRequest(0, recipeName!, "null", string.Empty, 10, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "name");
    }

    [Theory]
    [InlineData("1")]
    [InlineData("Really Long_Name! @ llsla;lad;lsf asdflk;asdfjkl;jkl;asd")]
    public void Recipe_valid_when_name_not_empty(string recipeName)
    {
        var recipe = new SaveRecipeRequest(0, recipeName, "null", string.Empty, 10, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-1000)]
    public void Recipe_invalid_when_cook_time_negative(int? time)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, time, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "cookTimeMinutes");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    public void Recipe_valid_when_cook_time_null_or_positive(int? time)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, time, 10, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-1000)]
    public void Recipe_invalid_when_meal_planning_sides_count_negative(int? count)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, 10, false, count, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "mealPlanningSidesCount");
    }

    [Fact]
    public void Recipe_invalid_when_meal_planning_sides_count_null()
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, 10, false, null, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "mealPlanningSidesCount");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    public void Recipe_valid_when_meal_planning_sides_count_non_negative(int count)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, 10, false, count, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Recipe_invalid_when_grocery_item_quantity_null()
    {
        var groceryItems = new List<SaveRecipeRequestGroceryItem>
        {
            new(7, 1, 1),
            new(8, null, 2),
        };
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, 10, false, 2, groceryItems, []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "groceryItems-8-quantity");
        Assert.DoesNotContain(result.Failures, x => x.UiHandle == "groceryItems-7-quantity");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Recipe_invalid_when_grocery_item_quantity_less_than_one(int quantity)
    {
        var groceryItems = new List<SaveRecipeRequestGroceryItem>
        {
            new(7, 1, 1),
            new(8, quantity, 2),
        };
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, 10, false, 2, groceryItems, []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "groceryItems-8-quantity");
        Assert.DoesNotContain(result.Failures, x => x.UiHandle == "groceryItems-7-quantity");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-1000)]
    public void Recipe_invalid_when_prep_time_negative(int? time)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, time, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsFailed);
        Assert.Contains(result.Failures, x => x.UiHandle == "prepTimeMinutes");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    public void Recipe_valid_when_prep_time_null_or_positive(int? time)
    {
        var recipe = new SaveRecipeRequest(0, "null", "null", string.Empty, 10, time, false, 2, [], []);
        var validator = new SaveRecipeRequestValidator();
        var result = validator.Validate(recipe);

        Assert.True(result.IsSuccess);
    }
}
