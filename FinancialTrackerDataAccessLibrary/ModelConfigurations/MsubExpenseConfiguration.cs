using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MsubExpenseConfiguration : IEntityTypeConfiguration<MsubExpense>
    {
        public void Configure(EntityTypeBuilder<MsubExpense> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__MSubExpe__3214EC07DBB3A3C6");
            builder.ToTable("MSubExpense");
            builder.Property(e => e.Name).HasMaxLength(50);
            builder.HasOne(d => d.Expense).WithMany(p => p.MsubExpenses)
                .HasForeignKey(d => d.ExpenseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubExpense_Expense");

        }
    }
}
