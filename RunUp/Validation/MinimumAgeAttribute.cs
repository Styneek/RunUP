using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RunUp.Validation
{
    public class MinimumAgeAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly int _years;

        public MinimumAgeAttribute(int years)
        {
            _years = years;
            ErrorMessage = $"Musisz mieć co najmniej {years} lat, żeby się zapisać.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime birthDate)
                return ValidationResult.Success;

            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age))
                age--;

            if (age < _years)
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
        
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-minimumage"] = ErrorMessage!;
            context.Attributes["data-val-minimumage-years"] = _years.ToString();
        }
    }
}
