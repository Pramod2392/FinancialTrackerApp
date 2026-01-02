using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Debit
{
    public int Id { get; set; }

    public int ExpenseId { get; set; }

    public int SubExpenseId { get; set; }

    public double Amount { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Mexpense Expense { get; set; } = null!;

    public virtual MsubExpense SubExpense { get; set; } = null!;
}
