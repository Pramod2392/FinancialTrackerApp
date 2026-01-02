using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class SavingConfiguration : IEntityTypeConfiguration<Saving>
    {
        public void Configure(EntityTypeBuilder<Saving> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__Saving__3214EC07FE3142C4");
            builder.ToTable("Saving");
            builder.Property(e => e.Description).HasMaxLength(50);
            builder.HasOne(d => d.Investment).WithMany(p => p.Savings)
                .HasForeignKey(d => d.InvestmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Saving_Investment");
            builder.HasOne(d => d.InvestmentType).WithMany(p => p.Savings)
                .HasForeignKey(d => d.InvestmentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Saving_InvestmentType");
        }
    }
}
