using FoodStuffs.Model.Events.MealPlans.Models;
using VoidCore.Model.Functional;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.MealPlans;

public class SaveMealPlanRequestValidator : RuleValidatorAbstract<SaveMealPlanRequest>
{
    public SaveMealPlanRequestValidator()
    {
        CreateRule(new Failure("Name is required.", "name"))
            .InvalidWhen(entity => string.IsNullOrWhiteSpace(entity.Name));

        // One failure for every excluded grocery item in error. The UI handle is excludedGroceryItems-{id}-quantity.
        CreateRuleForEach(entity => entity.ExcludedGroceryItems, item => new Failure("Excluded grocery items quantity is required.", QuantityHandle(item)))
            .InvalidWhen(item => item.Quantity is null);

        CreateRuleForEach(entity => entity.ExcludedGroceryItems, item => new Failure("Excluded grocery items quantity must be 1 or greater.", QuantityHandle(item)))
            .InvalidWhen(item => item.Quantity <= 0);
    }

    private static string QuantityHandle(SaveMealPlanRequestExcludedGroceryItem item)
    {
        return $"excludedGroceryItems-{item.Id}-quantity";
    }
}
