using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Mincome
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Credit> Credits { get; set; } = new List<Credit>();

    public virtual ICollection<MsubIncome> MsubIncomes { get; set; } = new List<MsubIncome>();
}
