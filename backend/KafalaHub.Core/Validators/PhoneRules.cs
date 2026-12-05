using FluentValidation;
using PhoneNumbers;

namespace KafalaHub.Core.Validators
{
    public static class PhoneRules
    {
        private static readonly PhoneNumberUtil PhoneUtil =
            PhoneNumberUtil.GetInstance();

        public static IRuleBuilderOptions<T, string> MustBeValidPhone<T>(
            this IRuleBuilder<T, string> rule,
            string defaultRegion = "JO") =>
            rule.Must(phone => IsValid(phone, defaultRegion))
                .WithMessage("Phone number is not valid");

        public static bool IsValid(
            string? phone,
            string defaultRegion = "JO")
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            try
            {
                var number = PhoneUtil.Parse(phone, defaultRegion);
                return PhoneUtil.IsValidNumber(number);
            }
            catch (NumberParseException)
            {
                return false;
            }
        }

        public static string Normalize(
            string phone,
            string defaultRegion = "JO") =>
            PhoneUtil.Format(
                PhoneUtil.Parse(phone, defaultRegion),
                PhoneNumberFormat.E164);
    }
}
