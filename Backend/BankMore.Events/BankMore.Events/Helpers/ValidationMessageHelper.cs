using FluentValidation.Results;

namespace BankMore.Events.Helpers
{
    public static class ValidationMessageHelper
    {
        public static string CreateMessageFromFailures(IEnumerable<ValidationFailure> failures)
        {
            return string.Join(" | ", failures.Select(f => $"{f.PropertyName}: {f.ErrorMessage}"));
        }
    }
}
