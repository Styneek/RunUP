using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RunUp.Validation
{
    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public FutureDateAttribute()
        {
            ErrorMessage = "Data startu nie może być z przeszłości.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date && date < DateTime.Now)
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-futuredate"] = ErrorMessage!;
        }
    }
}
