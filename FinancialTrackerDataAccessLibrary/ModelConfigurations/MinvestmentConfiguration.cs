using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MinvestmentConfiguration : IEntityTypeConfiguration<Minvestment>
    {
        public void Configure(EntityTypeBuilder<Minvestment> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__MInvestm__3214EC0773319571");
            builder.ToTable("MInvestment");
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.Name).HasMaxLength(50);

        }
    }
}
