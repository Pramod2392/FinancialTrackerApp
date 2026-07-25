using FinancialTrackerServiceLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FinancialTrackerServiceLayer.DTOs
{
    public record DebitSaveRequestDTO([Required] DateOnly DebitDate, [Required] [NotNull] [ExpenseTypeValidator] string ExpenseType, [Required] [NotNull] [ExpenseSubTypeValidator] string ExpenseSubType, decimal Amount, string Description)
    {
    }

    public partial class ExpenseTypeValidator : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (Enum.TryParse<ExpenseTypeEnum>(value?.ToString(), true, out _))
            {
                return ValidationResult.Success;                
            }

            return new ValidationResult("Expense type is unknown");

        }
    }

    public partial class ExpenseSubTypeValidator : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (Enum.TryParse<ExpenseSubTypeEnum>(value?.ToString(), true, out _))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Expense Sub Type is unknown");
        }
    }
}
