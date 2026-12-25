using System.Net.Mail;
using System.Text.RegularExpressions;
using Sunny.UI;

namespace EMini_Wallet;

internal static class AccountValidation
{
    internal static string? Identifier(string value) =>
        string.IsNullOrWhiteSpace(value) ? "Enter your name, email or phone number." :
        value.Trim().Length > 50 ? "Use at most 50 characters to log in." : null;

    internal static string? FullName(string value) =>
        string.IsNullOrWhiteSpace(value) ? "Enter your full name." :
        value.Trim().Length > 50 ? "Your name must be 50 characters or fewer." :
        !value.Any(char.IsLetter) ? "Your name must contain a letter." : null;

    internal static string? Phone(string value) =>
        string.IsNullOrWhiteSpace(value) ? "Enter your phone number." :
        Regex.IsMatch(value.Trim(), @"\A\+?[0-9]{7,15}\z") ? null :
        "Use 7–15 digits with an optional leading +.";

    internal static string? Email(string value)
    {
        value = value.Trim();
        if (value.Length == 0) return "Enter your email address.";
        if (value.Length > 50) return "Your email must be 50 characters or fewer.";
        return value.All(char.IsAscii) && MailAddress.TryCreate(value, out var address)
            && address.Address == value ? null : "Enter a valid email address.";
    }

    internal static string? Pin(string value) =>
        value.Length == 0 ? "Enter your PIN." :
        Regex.IsMatch(value, @"\A[0-9]{4,6}\z") ? null : "Use 4–6 digits for your PIN.";

    internal static string? Confirm(string pin, string confirm) =>
        confirm.Length == 0 ? "Confirm your PIN." :
        pin != confirm ? "The PINs do not match." : null;
}

internal sealed class AccountFields
{
    private readonly ErrorProvider errors;
    private readonly List<(UITextBox Field, Func<string?> Validate)> fields = new();

    internal AccountFields(Form form)
    {
        errors = new ErrorProvider { ContainerControl = form, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        form.Disposed += (_, _) => errors.Dispose();
    }

    internal void Add(UITextBox field, Func<string, string?> rule)
    {
        fields.Add((field, () => rule(field.Text)));
        errors.SetIconPadding(field, 5);
        field.TextChanged += (_, _) => errors.SetError(field, rule(field.Text));
    }

    internal static void RestrictPin(UITextBox field)
    {
        field.MaxLength = 6;
        field.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar))
                e.Handled = true;
        };
    }

    internal void AddPin(UITextBox pin, UITextBox? confirm = null)
    {
        RestrictPin(pin);
        Add(pin, AccountValidation.Pin);
        if (confirm == null) return;
        RestrictPin(confirm);
        string? Match(string value) => AccountValidation.Confirm(pin.Text, value);
        Add(confirm, Match);
        pin.TextChanged += (_, _) =>
        {
            if (confirm.Text.Length > 0) errors.SetError(confirm, Match(confirm.Text));
        };
    }

    internal void Validate()
    {
        UITextBox? first = null;
        foreach (var (field, validate) in fields)
        {
            var error = validate();
            errors.SetError(field, error);
            if (error != null) first ??= field;
        }
        if (first == null) return;
        first.Focus();
        throw new ArgumentException(errors.GetError(first));
    }
}
