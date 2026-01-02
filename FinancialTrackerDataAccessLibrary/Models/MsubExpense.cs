using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class MsubExpense
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ExpenseId { get; set; }

    public virtual ICollection<Debit> Debits { get; set; } = new List<Debit>();

    public virtual Mexpense Expense { get; set; } = null!;
}
