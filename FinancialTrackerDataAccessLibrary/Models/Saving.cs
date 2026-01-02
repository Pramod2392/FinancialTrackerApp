using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Saving
{
    public int Id { get; set; }

    public double Amount { get; set; }

    public string? Description { get; set; }

    public DateOnly CreatedDate { get; set; }

    public int InvestmentId { get; set; }

    public int InvestmentTypeId { get; set; }

    public virtual Minvestment Investment { get; set; } = null!;

    public virtual MinvestmentType InvestmentType { get; set; } = null!;
}
