using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Mexpense
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Debit> Debits { get; set; } = new List<Debit>();

    public virtual ICollection<MsubExpense> MsubExpenses { get; set; } = new List<MsubExpense>();
}
