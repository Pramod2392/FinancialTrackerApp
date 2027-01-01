using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTrackerServiceLayer.DTOs
{
    public record class GetAllSubExpenseByExpenseIdResponseDTO(int Id, string SubExpense)
    {
    }
}
