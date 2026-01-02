using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MincomeConfiguration : IEntityTypeConfiguration<Mincome>
    {
        public void Configure(EntityTypeBuilder<Mincome> builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__MIncome__3214EC07D6A8E890");
            builder.ToTable("MIncome");
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.Name).HasMaxLength(50);

        }
    }
}
