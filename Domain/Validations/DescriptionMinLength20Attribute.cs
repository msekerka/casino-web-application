using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Casino.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class DescriptionMinLength20Attribute : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is string text)
            {
                if (text == string.Empty)
                    return ValidationResult.Success;

                if (text.Length >= 20)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult(
                        $"The {validationContext.MemberName} field must contain at least 20 characters."
                    );
                }
            }

            throw new NotImplementedException(
                $"{nameof(DescriptionMinLength20Attribute)} is not implemented for type {value.GetType()}"
            );
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            if (!context.Attributes.ContainsKey("data-val"))
                context.Attributes.Add("data-val", "true");

            context.Attributes.Add(
                "data-val-descriptionminlength20",
                $"The {context.ModelMetadata.Name} field must contain at least 20 characters."
            );
        }
    }
}
