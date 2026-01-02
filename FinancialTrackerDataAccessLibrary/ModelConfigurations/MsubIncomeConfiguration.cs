using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MsubIncomeConfiguration : IEntityTypeConfiguration<MsubIncome>
    {
        public void Configure(EntityTypeBuilder<MsubIncome> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__MSubInco__3214EC074648C2E9");
            builder.ToTable("MSubIncome");
            builder.Property(e => e.Name).HasMaxLength(50);
            builder.HasOne(d => d.Income).WithMany(p => p.MsubIncomes)
                .HasForeignKey(d => d.IncomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubIncome_Income");
        }
    }
}
