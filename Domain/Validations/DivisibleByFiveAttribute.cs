using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Casino.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class DivisibleByFiveAttribute : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is int number)
            {
                if (number % 5 == 0)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult(
                        $"The {validationContext.MemberName} field must be divisible by 5."
                    );
                }
            }

            throw new NotImplementedException(
                $"{nameof(DivisibleByFiveAttribute)} is not implemented for type {value.GetType()}"
            );
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            if (!context.Attributes.ContainsKey("data-val"))
                context.Attributes.Add("data-val", "true");

            context.Attributes.Add(
                "data-val-divisiblebyfive",
                $"The {context.ModelMetadata.Name} field must be divisible by 5."
            );
        }
    }
}
