using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MinvestmentTypeConfiguration : IEntityTypeConfiguration<MinvestmentType>
    {
        public void Configure(EntityTypeBuilder<MinvestmentType> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__MInvestm__3214EC075CD8CF85");
            builder.ToTable("MInvestmentType");
            builder.Property(e => e.Name).HasMaxLength(50);

        }
    }
}
