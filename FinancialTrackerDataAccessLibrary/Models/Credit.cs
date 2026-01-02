using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Credit
{
    public int Id { get; set; }

    public double Amount { get; set; }

    public string? Description { get; set; }

    public string? CreatedDate { get; set; }

    public int IncomeId { get; set; }

    public int SubIncomeId { get; set; }

    public virtual Mincome Income { get; set; } = null!;

    public virtual MsubIncome SubIncome { get; set; } = null!;
}
