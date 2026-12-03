using FoodStuffs.Model.Events.Recipes.Models;
using VoidCore.Model.Functional;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.Recipes;

public class SaveRecipeRequestValidator : RuleValidatorAbstract<SaveRecipeRequest>
{
    public SaveRecipeRequestValidator()
    {
        CreateRule(new Failure("Name is required.", "name"))
            .InvalidWhen(entity => string.IsNullOrWhiteSpace(entity.Name));

        // One failure for every grocery item in error, so the editor can mark each row. The UI handle is groceryItems-{id}-quantity.
        CreateRuleForEach(entity => entity.GroceryItems, item => new Failure("Grocery items quantity is required.", QuantityHandle(item)))
            .InvalidWhen(item => item.Quantity is null);

        CreateRuleForEach(entity => entity.GroceryItems, item => new Failure("Grocery items quantity must be 1 or greater.", QuantityHandle(item)))
            .InvalidWhen(item => item.Quantity <= 0);

        CreateRule(new Failure("Side count is required.", "mealPlanningSidesCount"))
            .InvalidWhen(entity => entity.MealPlanningSidesCount is null);

        CreateRule(new Failure("Side count must be 0 or greater.", "mealPlanningSidesCount"))
            .InvalidWhen(entity => entity.MealPlanningSidesCount < 0);

        CreateRule(new Failure("Cook time must be 0 or greater.", "cookTimeMinutes"))
            .InvalidWhen(entity => entity.CookTimeMinutes < 0);

        CreateRule(new Failure("Prep time must be 0 or greater.", "prepTimeMinutes"))
            .InvalidWhen(entity => entity.PrepTimeMinutes < 0);

        CreateRule(new Failure("Category names can't be longer than 450 characters.", "categories"))
            .InvalidWhen(entity => entity.Categories?.Exists(x => x.Length > 450) ?? false);
    }

    private static string QuantityHandle(SaveRecipeRequestGroceryItem item)
    {
        return $"groceryItems-{item.Id}-quantity";
    }
}
