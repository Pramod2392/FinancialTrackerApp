using System;
using System.Collections.Generic;

namespace FinancialTrackerDataAccessLibrary.Models;

public partial class Minvestment
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Saving> Savings { get; set; } = new List<Saving>();
}
