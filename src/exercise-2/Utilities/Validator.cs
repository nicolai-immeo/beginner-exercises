using System.ComponentModel.DataAnnotations;

namespace exercise_2.Utilities
{
    internal class SimpleValidator
    {
        public static bool TryValidate<T>(T obj, out string errors)
        {
            if (obj == null)
            {
                errors = "Must contain valid payload";
                return false;
            }

            var validationContext = new ValidationContext(obj);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(obj, validationContext, validationResults, true);
            errors = isValid ? string.Empty : string.Join(", ", validationResults.Select(v => v.ErrorMessage));
            return isValid;
        }
    }
}
