using FinancialTrackerDataAccessLibrary;
using FinancialTrackerServiceLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FinancialTrackerServiceLayer.DTOs
{
    public record DebitSaveRequestDTO([Required] DateOnly DebitDate, [Required] [NotNull] int expenseTypeId, [Required] [NotNull] int expenseSubTypeId, decimal Amount, string Description)
    {
    }
}
