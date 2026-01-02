using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class DebitConfiguration : IEntityTypeConfiguration<Debit>
    {
        public void Configure(EntityTypeBuilder<Debit> builder)
        {

            builder.HasKey(e => e.Id).HasName("PK__Debit__3214EC07C3BF2D0C");

            builder.ToTable("Debit");

            builder.Property(e => e.CreatedDate).HasColumnType("datetime");
            builder.Property(e => e.Description).HasMaxLength(50);

            builder.HasOne(d => d.Expense).WithMany(p => p.Debits)
                .HasForeignKey(d => d.ExpenseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Debit_Expense");

            builder.HasOne(d => d.SubExpense).WithMany(p => p.Debits)
                .HasForeignKey(d => d.SubExpenseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Debit_SubExpense");

        }
    }
}
