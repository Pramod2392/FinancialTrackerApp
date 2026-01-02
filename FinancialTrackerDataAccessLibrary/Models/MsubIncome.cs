using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class MsubIncome
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IncomeId { get; set; }

    public virtual ICollection<Credit> Credits { get; set; } = new List<Credit>();

    public virtual Mincome Income { get; set; } = null!;
}
