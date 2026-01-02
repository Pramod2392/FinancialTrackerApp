using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class CreditConfiguration : IEntityTypeConfiguration<Credit>
    {
        public void Configure(EntityTypeBuilder<Credit> builder)
        {

            builder.HasKey(e => e.Id).HasName("PK__Credit__3214EC07CD95D29A");

            builder.ToTable("Credit");

            builder.Property(e => e.CreatedDate).HasMaxLength(50);
            builder.Property(e => e.Description).HasMaxLength(50);

            builder.HasOne(d => d.Income).WithMany(p => p.Credits)
                .HasForeignKey(d => d.IncomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Credit_Income");

            builder.HasOne(d => d.SubIncome).WithMany(p => p.Credits)
                .HasForeignKey(d => d.SubIncomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Credit_SubIncome");

        }
    }
}
