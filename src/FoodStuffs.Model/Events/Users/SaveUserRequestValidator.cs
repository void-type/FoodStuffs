using FoodStuffs.Model.Events.Users.Models;
using System.Net.Mail;
using VoidCore.Model.Functional;
using VoidCore.Model.RuleValidator;

namespace FoodStuffs.Model.Events.Users;

public class SaveUserRequestValidator : RuleValidatorAbstract<SaveUserRequest>
{
    public SaveUserRequestValidator()
    {
        CreateRule(new Failure("Email is required.", "email"))
            .InvalidWhen(entity => string.IsNullOrWhiteSpace(entity.Email));

        CreateRule(new Failure("Email can't be longer than 320 characters.", "email"))
            .InvalidWhen(entity => entity.Email?.Length > 320);

        CreateRule(new Failure("Email isn't a valid email address.", "email"))
            .InvalidWhen(entity => !string.IsNullOrWhiteSpace(entity.Email) && !IsEmailAddress(entity.Email));
    }

    private static bool IsEmailAddress(string value)
    {
        var trimmed = value.Trim();

        // MailAddress also accepts display names like "Name <a@b.com>", so require the parsed address to be the whole input.
        return MailAddress.TryCreate(trimmed, out var address)
            && string.Equals(address.Address, trimmed, StringComparison.Ordinal);
    }
}
