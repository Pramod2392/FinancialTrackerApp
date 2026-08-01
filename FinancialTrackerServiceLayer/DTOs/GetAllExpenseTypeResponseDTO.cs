using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer.DTOs
{
    public record class GetAllExpenseTypeResponseDTO(int Id, string ExpenseType)
    {
        //public int Id { get; set; }
        //public string ExpenseType { get; set; }
    }
}
